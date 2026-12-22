using TravelAgency.Domain.Enums;

namespace TravelAgency.Application.Bookings;

public sealed record CreateBookingRequest(
    Guid TourId,
    string CustomerName,
    string? CustomerEmail,
    int SeatsCount);

public sealed record BookingResponse(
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

public sealed record BookingQuery
{
    public BookingStatus? Status { get; init; }
    public string? Search { get; init; }
    public Guid? TourId { get; init; }
    public int? Page { get; init; }
    public int? PageSize { get; init; }
}

public sealed record BookingSearchCriteria(
    BookingStatus? Status,
    string? Search,
    Guid? TourId,
    int Page,
    int PageSize);
