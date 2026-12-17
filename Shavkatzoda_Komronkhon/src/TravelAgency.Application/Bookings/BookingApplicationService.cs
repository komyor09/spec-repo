using Microsoft.Extensions.Logging;
using TravelAgency.Application.Common;
using TravelAgency.Application.Common.Diagnostics;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Common;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Application.Bookings;

public interface IBookingApplicationService
{
    Task<Result<BookingResponse>> CreateBookingAsync(CreateBookingRequest request, RequestingUser user, CancellationToken ct = default);
    Task<Result<BookingResponse>> GetByIdAsync(Guid id, RequestingUser user, CancellationToken ct = default);
    Task<IReadOnlyList<BookingResponse>> GetMyBookingsAsync(RequestingUser user, CancellationToken ct = default);
    Task<Result<PagedResult<BookingResponse>>> SearchAsync(BookingQuery query, CancellationToken ct = default);
    Task<Result<BookingResponse>> CancelAsync(Guid id, RequestingUser user, CancellationToken ct = default);
    Task<Result<BookingResponse>> ConfirmAsync(Guid id, CancellationToken ct = default);
}

public sealed class BookingApplicationService(
    ITourRepository tourRepository,
    IBookingRepository bookingRepository,
    TravelAgencyMetrics metrics,
    IEventBus eventBus,
    TimeProvider timeProvider,
    ILogger<BookingApplicationService> logger) : IBookingApplicationService
{
    public async Task<Result<BookingResponse>> CreateBookingAsync(
        CreateBookingRequest request,
        RequestingUser user,
        CancellationToken ct = default)
    {
        var tour = await tourRepository.GetByIdAsync(request.TourId, ct);
        if (tour is null)
            return Error.NotFound("Tour.NotFound", $"Тур с ID '{request.TourId}' не найден.");

        // Клиент всегда бронирует на свой аккаунт; сотрудник агентства может оформить бронь на любого туриста.
        var customerEmail = user.IsStaff && !string.IsNullOrWhiteSpace(request.CustomerEmail)
            ? request.CustomerEmail
            : user.Email;
        Guid? ownerId = user.IsStaff && !string.Equals(
            EmailAddress.Normalize(customerEmail), user.Email, StringComparison.Ordinal)
            ? null
            : user.Id;

        var bookingResult = Booking.Create(
            tour,
            ownerId,
            request.CustomerName,
            customerEmail,
            request.SeatsCount,
            UtcNow);

        if (bookingResult.IsFailure)
            return bookingResult.Error;

        var booking = bookingResult.Value;

        try
        {
            await bookingRepository.AddAsync(booking, ct);
            // Тур и бронь сохраняются одной транзакцией; RowVersion тура защищает от овербукинга.
            await tourRepository.UpdateAsync(tour, ct);
        }
        catch (ConcurrencyConflictException)
        {
            return Error.Conflict(
                "Booking.ConcurrencyConflict",
                "Кто-то только что забронировал места в этом туре параллельно с вами. Пожалуйста, повторите попытку.");
        }

        metrics.RecordBookingCreated(tour.Title, booking.SeatsCount, booking.TotalPrice);
        await PublishSafelyAsync(
            new BookingCreatedEvent(booking.Id, booking.TourId, booking.CustomerEmail, booking.CreatedAtUtc),
            ct);

        return ToResponse(booking, tour);
    }

    public async Task<Result<BookingResponse>> GetByIdAsync(Guid id, RequestingUser user, CancellationToken ct = default)
    {
        var bookingResult = await GetAccessibleBookingAsync(id, user, ct);
        return bookingResult.IsFailure
            ? bookingResult.Error
            : ToResponse(bookingResult.Value, bookingResult.Value.Tour);
    }

    public async Task<IReadOnlyList<BookingResponse>> GetMyBookingsAsync(RequestingUser user, CancellationToken ct = default)
    {
        var bookings = await bookingRepository.GetForCustomerAsync(user.Id, user.Email, ct);
        return bookings.Select(b => ToResponse(b, b.Tour)).ToList();
    }

    public async Task<Result<PagedResult<BookingResponse>>> SearchAsync(BookingQuery query, CancellationToken ct = default)
    {
        if (query.Status is { } status && !Enum.IsDefined(status))
            return Error.Validation("Booking.InvalidStatus", "Неизвестный статус брони.");

        var (page, pageSize) = Paging.Normalize(query.Page, query.PageSize);
        var criteria = new BookingSearchCriteria(
            query.Status,
            string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            query.TourId,
            page,
            pageSize);

        var bookings = await bookingRepository.SearchAsync(criteria, ct);
        return bookings.Map(b => ToResponse(b, b.Tour));
    }

    public async Task<Result<BookingResponse>> CancelAsync(Guid id, RequestingUser user, CancellationToken ct = default)
    {
        var bookingResult = await GetAccessibleBookingAsync(id, user, ct);
        if (bookingResult.IsFailure)
            return bookingResult.Error;

        var booking = bookingResult.Value;
        var tour = booking.Tour ?? await tourRepository.GetByIdAsync(booking.TourId, ct);
        if (tour is null)
            return Error.NotFound("Tour.NotFound", "Тур, к которому относится бронь, не найден.");

        var cancel = booking.Cancel(tour, UtcNow);
        if (cancel.IsFailure)
            return cancel.Error;

        try
        {
            await tourRepository.UpdateAsync(tour, ct);
        }
        catch (ConcurrencyConflictException)
        {
            return Error.Conflict("Booking.ConcurrencyConflict", "Данные тура изменились. Повторите попытку отмены.");
        }

        metrics.RecordBookingCancelled(tour.Title);
        await PublishSafelyAsync(
            new BookingCancelledEvent(booking.Id, booking.TourId, booking.CustomerEmail, booking.CancelledAtUtc ?? UtcNow),
            ct);

        return ToResponse(booking, tour);
    }

    public async Task<Result<BookingResponse>> ConfirmAsync(Guid id, CancellationToken ct = default)
    {
        var booking = await bookingRepository.GetByIdAsync(id, ct);
        if (booking is null)
            return BookingNotFound(id);

        var confirm = booking.Confirm();
        if (confirm.IsFailure)
            return confirm.Error;

        await bookingRepository.SaveChangesAsync(ct);
        return ToResponse(booking, booking.Tour);
    }

    private async Task<Result<Booking>> GetAccessibleBookingAsync(Guid id, RequestingUser user, CancellationToken ct)
    {
        var booking = await bookingRepository.GetByIdAsync(id, ct);

        // Чужая бронь для клиента неотличима от несуществующей — не раскрываем факт её наличия.
        if (booking is null || (!user.IsStaff && !booking.BelongsTo(user.Id, user.Email)))
            return BookingNotFound(id);

        return booking;
    }

    private async Task PublishSafelyAsync<TEvent>(TEvent message, CancellationToken ct)
        where TEvent : class
    {
        // Бронь уже сохранена: недоступность брокера не должна превращать успешную операцию в ошибку 500.
        try
        {
            await eventBus.PublishAsync(message, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Не удалось опубликовать событие {EventType}", typeof(TEvent).Name);
        }
    }

    private DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;

    private static Error BookingNotFound(Guid id) => Error.NotFound("Booking.NotFound", $"Бронь с ID '{id}' не найдена.");

    internal static BookingResponse ToResponse(Booking b, Tour? tour) =>
        new(
            b.Id,
            b.TourId,
            tour?.Title ?? string.Empty,
            tour?.Destination ?? string.Empty,
            tour?.ImageUrl,
            tour?.StartDate,
            tour?.EndDate,
            b.CustomerName,
            b.CustomerEmail,
            b.SeatsCount,
            b.TotalPrice,
            b.Status.ToString(),
            b.CreatedAtUtc,
            b.CancelledAtUtc);
}
