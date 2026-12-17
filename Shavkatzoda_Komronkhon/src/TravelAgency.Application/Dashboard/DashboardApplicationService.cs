using TravelAgency.Application.Interfaces;

namespace TravelAgency.Application.Dashboard;

public sealed record TopTourStatistics(Guid TourId, string Title, string Destination, int BookingsCount, int SeatsSold, decimal Revenue);

public sealed record BookingStatistics(
    int TotalBookings,
    int PendingBookings,
    int ConfirmedBookings,
    int CancelledBookings,
    int SeatsSold,
    decimal ConfirmedRevenue,
    decimal PendingRevenue,
    int ActiveTours,
    int RegisteredCustomers,
    IReadOnlyList<TopTourStatistics> TopTours);

public interface IDashboardApplicationService
{
    Task<BookingStatistics> GetStatisticsAsync(CancellationToken ct = default);
}

public sealed class DashboardApplicationService(IBookingRepository bookingRepository) : IDashboardApplicationService
{
    private const int TopToursCount = 5;

    public Task<BookingStatistics> GetStatisticsAsync(CancellationToken ct = default) =>
        bookingRepository.GetStatisticsAsync(TopToursCount, ct);
}
