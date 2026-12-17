namespace TravelAgency.Web.Services;

// Контракты REST API TravelAgency (v1). Веб-клиент намеренно не ссылается на сборки бэкенда:
// граница между UI и API — только HTTP.

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;

    public static PagedResult<T> Empty => new([], 1, 1, 0);
}

public sealed record AuthResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    Guid UserId,
    string FullName,
    string Email,
    string Role);

public sealed record TourDto(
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

public sealed record TourUpsertRequest(
    string Title,
    string Destination,
    decimal Price,
    int AvailableSeats,
    DateTime StartDate,
    DateTime EndDate,
    string? Description,
    string? ImageUrl);

public sealed record TourSearchQuery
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
    public string? SortBy { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 9;
}

public sealed record BookingDto(
    Guid Id,
    Guid TourId,
    string TourTitle,
    string TourDestination,
    string? TourImageUrl,
    DateTime? TourStartDate,
    DateTime? TourEndDate,
    string CustomerName,
    string CustomerEmail,
    int SeatsCount,
    decimal TotalPrice,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? CancelledAtUtc);

public sealed record CreateBookingRequest(Guid TourId, string CustomerName, string? CustomerEmail, int SeatsCount);

public sealed record ReviewDto(Guid Id, Guid TourId, string AuthorName, int Rating, string Comment, DateTime CreatedAtUtc);

public sealed record ReviewEligibilityDto(bool CanReview, string? Reason);

public sealed record DocumentDto(
    Guid Id,
    Guid? BookingId,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string Category,
    string Sha256Checksum,
    DateTime UploadedAtUtc);

public sealed record UserDto(Guid Id, string FullName, string Email, string Role, DateTime CreatedAtUtc);

public sealed record TopTourDto(Guid TourId, string Title, string Destination, int BookingsCount, int SeatsSold, decimal Revenue);

public sealed record DashboardDto(
    int TotalBookings,
    int PendingBookings,
    int ConfirmedBookings,
    int CancelledBookings,
    int SeatsSold,
    decimal ConfirmedRevenue,
    decimal PendingRevenue,
    int ActiveTours,
    int RegisteredCustomers,
    IReadOnlyList<TopTourDto> TopTours);

public sealed record FileDownload(Stream Content, string ContentType, string FileName);
