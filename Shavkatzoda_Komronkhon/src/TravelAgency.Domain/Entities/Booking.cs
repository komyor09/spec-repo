using TravelAgency.Domain.Common;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Domain.Entities;

public sealed class Booking : BaseEntity
{
    public const int CustomerNameMaxLength = 150;
    public const int MaxSeatsPerBooking = 20;

    private Booking() { }

    public Guid TourId { get; private set; }
    public Guid? UserId { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public string CustomerEmail { get; private set; } = string.Empty;
    public int SeatsCount { get; private set; }
    public decimal TotalPrice { get; private set; }
    public BookingStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }

    public Tour? Tour { get; private set; }

    public static Result<Booking> Create(
        Tour tour,
        Guid? userId,
        string customerName,
        string customerEmail,
        int seatsCount,
        DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(customerName) || customerName.Trim().Length > CustomerNameMaxLength)
            return Error.Validation("Booking.InvalidCustomer", $"Имя туриста обязательно и не длиннее {CustomerNameMaxLength} символов.");

        if (!EmailAddress.IsValid(customerEmail))
            return Error.Validation("Booking.InvalidEmail", "Указан некорректный Email туриста.");

        if (seatsCount > MaxSeatsPerBooking)
            return Error.Validation("Booking.TooManySeats", $"За одно бронирование можно забронировать не более {MaxSeatsPerBooking} мест.");

        if (tour.HasStarted(utcNow))
            return Error.Conflict("Booking.TourAlreadyStarted", "Нельзя забронировать тур, который уже начался.");

        var reserveResult = tour.ReserveSeats(seatsCount);
        if (reserveResult.IsFailure)
            return reserveResult.Error;

        return new Booking
        {
            TourId = tour.Id,
            Tour = tour,
            UserId = userId,
            CustomerName = customerName.Trim(),
            CustomerEmail = EmailAddress.Normalize(customerEmail),
            SeatsCount = seatsCount,
            TotalPrice = tour.Price * seatsCount,
            Status = BookingStatus.Pending,
            CreatedAtUtc = utcNow
        };
    }

    public Result Confirm()
    {
        return Status switch
        {
            BookingStatus.Cancelled => Error.Conflict("Booking.AlreadyCancelled", "Нельзя подтвердить отменённую бронь."),
            BookingStatus.Confirmed => Error.Conflict("Booking.AlreadyConfirmed", "Бронь уже подтверждена."),
            _ => SetStatus(BookingStatus.Confirmed)
        };
    }

    public Result Cancel(Tour tour, DateTime utcNow)
    {
        if (tour.Id != TourId)
            throw new ArgumentException("Передан тур, не относящийся к этой брони.", nameof(tour));

        if (Status == BookingStatus.Cancelled)
            return Error.Conflict("Booking.AlreadyCancelled", "Бронь уже была отменена ранее.");

        if (tour.HasStarted(utcNow))
            return Error.Conflict("Booking.TourAlreadyStarted", "Нельзя отменить бронь тура, который уже начался.");

        var release = tour.ReleaseSeats(SeatsCount);
        if (release.IsFailure)
            return release;

        Status = BookingStatus.Cancelled;
        CancelledAtUtc = utcNow;
        return Result.Success();
    }

    public bool BelongsTo(Guid userId, string email) =>
        (UserId.HasValue && UserId.Value == userId)
        || string.Equals(CustomerEmail, EmailAddress.Normalize(email), StringComparison.Ordinal);

    private Result SetStatus(BookingStatus status)
    {
        Status = status;
        return Result.Success();
    }
}
