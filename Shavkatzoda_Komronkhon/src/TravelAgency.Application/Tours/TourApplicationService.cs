using TravelAgency.Application.Common;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Common;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Application.Tours;

public interface ITourApplicationService
{
    Task<Result<PagedResult<TourResponse>>> SearchAsync(TourQuery query, bool callerIsStaff, CancellationToken ct = default);
    Task<Result<TourResponse>> GetByIdAsync(Guid id, bool callerIsStaff, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetDestinationsAsync(CancellationToken ct = default);
    Task<Result<TourResponse>> CreateAsync(CreateTourRequest request, CancellationToken ct = default);
    Task<Result<TourResponse>> UpdateAsync(Guid id, UpdateTourRequest request, CancellationToken ct = default);
    Task<Result<TourResponse>> SetActiveAsync(Guid id, bool isActive, CancellationToken ct = default);
}

public sealed class TourApplicationService(
    ITourRepository tourRepository,
    TimeProvider timeProvider) : ITourApplicationService
{
    public async Task<Result<PagedResult<TourResponse>>> SearchAsync(
        TourQuery query,
        bool callerIsStaff,
        CancellationToken ct = default)
    {
        if (query.MinPrice < 0 || query.MaxPrice < 0)
            return Error.Validation("Tour.InvalidPriceRange", "Цена в фильтре не может быть отрицательной.");

        if (query.MinPrice > query.MaxPrice)
            return Error.Validation("Tour.InvalidPriceRange", "Минимальная цена не может быть больше максимальной.");

        if (query.StartFrom > query.StartTo)
            return Error.Validation("Tour.InvalidDateRange", "Дата «с» не может быть позже даты «по».");

        if (!Enum.IsDefined(query.SortBy))
            return Error.Validation("Tour.InvalidSort", "Неизвестный способ сортировки.");

        var (page, pageSize) = Paging.Normalize(query.Page, query.PageSize);

        // Неактивные и прошедшие туры видят только сотрудники агентства.
        var includeInactive = callerIsStaff && query.IncludeInactive;
        var includePast = callerIsStaff && query.IncludePast;

        var criteria = new TourSearchCriteria(
            Search: Clean(query.Search),
            Destination: Clean(query.Destination),
            MinPrice: query.MinPrice,
            MaxPrice: query.MaxPrice,
            StartFrom: query.StartFrom,
            StartTo: query.StartTo,
            MinSeats: query.MinSeats is > 0 ? query.MinSeats : null,
            IncludeInactive: includeInactive,
            NotStartedBeforeUtc: includePast ? null : timeProvider.GetUtcNow().UtcDateTime,
            SortBy: query.SortBy,
            Page: page,
            PageSize: pageSize);

        var tours = await tourRepository.SearchAsync(criteria, ct);
        return tours.Map(ToResponse);
    }

    public async Task<Result<TourResponse>> GetByIdAsync(Guid id, bool callerIsStaff, CancellationToken ct = default)
    {
        var tour = await tourRepository.GetByIdAsync(id, ct);

        if (tour is null || (!tour.IsActive && !callerIsStaff))
            return NotFound(id);

        return ToResponse(tour);
    }

    public Task<IReadOnlyList<string>> GetDestinationsAsync(CancellationToken ct = default) =>
        tourRepository.GetDestinationsAsync(ct);

    public async Task<Result<TourResponse>> CreateAsync(CreateTourRequest request, CancellationToken ct = default)
    {
        var tourResult = Tour.Create(
            request.Title,
            request.Destination,
            request.Price,
            request.AvailableSeats,
            request.StartDate,
            request.EndDate,
            request.Description,
            request.ImageUrl);

        if (tourResult.IsFailure)
            return tourResult.Error;

        await tourRepository.AddAsync(tourResult.Value, ct);
        return ToResponse(tourResult.Value);
    }

    public async Task<Result<TourResponse>> UpdateAsync(Guid id, UpdateTourRequest request, CancellationToken ct = default)
    {
        var tour = await tourRepository.GetByIdAsync(id, ct);
        if (tour is null)
            return NotFound(id);

        var update = tour.Update(
            request.Title,
            request.Destination,
            request.Price,
            request.AvailableSeats,
            request.StartDate,
            request.EndDate,
            request.Description,
            request.ImageUrl);

        if (update.IsFailure)
            return update.Error;

        return await SaveAsync(tour, ct);
    }

    public async Task<Result<TourResponse>> SetActiveAsync(Guid id, bool isActive, CancellationToken ct = default)
    {
        var tour = await tourRepository.GetByIdAsync(id, ct);
        if (tour is null)
            return NotFound(id);

        if (isActive)
            tour.Activate();
        else
            tour.Deactivate();

        return await SaveAsync(tour, ct);
    }

    internal static TourResponse ToResponse(Tour t) =>
        new(
            t.Id,
            t.Title,
            t.Destination,
            t.Description,
            t.ImageUrl,
            t.Price,
            t.AvailableSeats,
            t.StartDate,
            t.EndDate,
            t.DurationDays,
            t.IsActive,
            Math.Round(t.AverageRating, 2),
            t.ReviewsCount);

    private async Task<Result<TourResponse>> SaveAsync(Tour tour, CancellationToken ct)
    {
        try
        {
            await tourRepository.UpdateAsync(tour, ct);
        }
        catch (ConcurrencyConflictException)
        {
            return Error.Conflict("Tour.ConcurrencyConflict", "Тур был изменён другим пользователем. Обновите страницу и повторите попытку.");
        }

        return ToResponse(tour);
    }

    private static Error NotFound(Guid id) => Error.NotFound("Tour.NotFound", $"Тур с ID '{id}' не найден.");

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
