namespace TravelAgency.Application.Tours;

public sealed record TourResponse(
    Guid Id,
    string Title,
    string Destination,
    string Description,
    string? ImageUrl,
    decimal Price,
    int AvailableSeats,
    DateTime StartDate,
    DateTime EndDate,
    int DurationDays,
    bool IsActive,
    double AverageRating,
    int ReviewsCount);

public sealed record CreateTourRequest(
    string Title,
    string Destination,
    decimal Price,
    int AvailableSeats,
    DateTime StartDate,
    DateTime EndDate,
    string? Description = null,
    string? ImageUrl = null);

public sealed record UpdateTourRequest(
    string Title,
    string Destination,
    decimal Price,
    int AvailableSeats,
    DateTime StartDate,
    DateTime EndDate,
    string? Description = null,
    string? ImageUrl = null);

public enum TourSortBy
{
    StartDate = 0,
    PriceAsc = 1,
    PriceDesc = 2,
    Rating = 3,
    Title = 4
}

/// <summary>Параметры поиска туров, приходящие из запроса.</summary>
public sealed record TourQuery
{
    public string? Search { get; init; }
    public string? Destination { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public DateTime? StartFrom { get; init; }
    public DateTime? StartTo { get; init; }
    public int? MinSeats { get; init; }
    public bool IncludeInactive { get; init; }
    public bool IncludePast { get; init; }
    public TourSortBy SortBy { get; init; } = TourSortBy.StartDate;
    public int? Page { get; init; }
    public int? PageSize { get; init; }
}

/// <summary>Нормализованные критерии поиска, которые получает репозиторий.</summary>
public sealed record TourSearchCriteria(
    string? Search,
    string? Destination,
    decimal? MinPrice,
    decimal? MaxPrice,
    DateTime? StartFrom,
    DateTime? StartTo,
    int? MinSeats,
    bool IncludeInactive,
    DateTime? NotStartedBeforeUtc,
    TourSortBy SortBy,
    int Page,
    int PageSize);
