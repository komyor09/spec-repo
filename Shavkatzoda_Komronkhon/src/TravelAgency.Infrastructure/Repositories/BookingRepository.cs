using Microsoft.EntityFrameworkCore;
using TravelAgency.Application.Bookings;
using TravelAgency.Application.Common;
using TravelAgency.Application.Dashboard;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;
using TravelAgency.Infrastructure.Persistence;

namespace TravelAgency.Infrastructure.Repositories;

public sealed class BookingRepository(TravelAgencyDbContext context) : IBookingRepository
{
    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.Bookings
            .Include(b => b.Tour)
            .FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<IReadOnlyList<Booking>> GetForCustomerAsync(Guid userId, string email, CancellationToken ct = default) =>
        await context.Bookings
            .AsNoTracking()
            .Include(b => b.Tour)
            .Where(b => b.UserId == userId || b.CustomerEmail == email)
            .OrderByDescending(b => b.CreatedAtUtc)
            .ToListAsync(ct);

    public Task<PagedResult<Booking>> SearchAsync(BookingSearchCriteria criteria, CancellationToken ct = default)
    {
        var query = context.Bookings.AsNoTracking().Include(b => b.Tour).AsQueryable();

        if (criteria.Status is { } status)
            query = query.Where(b => b.Status == status);

        if (criteria.TourId is { } tourId)
            query = query.Where(b => b.TourId == tourId);

        if (criteria.Search is { } search)
        {
            var lowered = search.ToLower();
            query = query.Where(b =>
                b.CustomerEmail.Contains(lowered)
                || b.CustomerName.ToLower().Contains(lowered)
                || b.Tour!.Title.ToLower().Contains(lowered));
        }

        return query
            .OrderByDescending(b => b.CreatedAtUtc)
            .ToPagedResultAsync(criteria.Page, criteria.PageSize, ct);
    }

    public Task<bool> HasConfirmedBookingAsync(Guid tourId, Guid userId, string email, CancellationToken ct = default) =>
        context.Bookings.AnyAsync(
            b => b.TourId == tourId
                 && b.Status == BookingStatus.Confirmed
                 && (b.UserId == userId || b.CustomerEmail == email),
            ct);

    public async Task<BookingStatistics> GetStatisticsAsync(int topToursCount, CancellationToken ct = default)
    {
        var byStatus = await context.Bookings
            .AsNoTracking()
            .GroupBy(b => b.Status)
            .Select(g => new { Status = g.Key, Count = g.Count(), Seats = g.Sum(b => b.SeatsCount), Revenue = g.Sum(b => b.TotalPrice) })
            .ToListAsync(ct);

        int CountOf(BookingStatus s) => byStatus.FirstOrDefault(x => x.Status == s)?.Count ?? 0;
        decimal RevenueOf(BookingStatus s) => byStatus.FirstOrDefault(x => x.Status == s)?.Revenue ?? 0;

        var topSales = await context.Bookings
            .AsNoTracking()
            .Where(b => b.Status != BookingStatus.Cancelled)
            .GroupBy(b => b.TourId)
            .Select(g => new { TourId = g.Key, Count = g.Count(), Seats = g.Sum(b => b.SeatsCount), Revenue = g.Sum(b => b.TotalPrice) })
            .OrderByDescending(x => x.Revenue)
            .Take(topToursCount)
            .ToListAsync(ct);

        var topTourIds = topSales.Select(x => x.TourId).ToList();
        var tourNames = await context.Tours
            .AsNoTracking()
            .Where(t => topTourIds.Contains(t.Id))
            .Select(t => new { t.Id, t.Title, t.Destination })
            .ToDictionaryAsync(t => t.Id, ct);

        var topTours = topSales
            .Select(x => new TopTourStatistics(
                x.TourId,
                tourNames.TryGetValue(x.TourId, out var tour) ? tour.Title : string.Empty,
                tourNames.TryGetValue(x.TourId, out var t2) ? t2.Destination : string.Empty,
                x.Count,
                x.Seats,
                x.Revenue))
            .ToList();

        var activeTours = await context.Tours.CountAsync(t => t.IsActive, ct);
        var customers = await context.Users.CountAsync(u => u.Role == UserRole.Customer, ct);

        return new BookingStatistics(
            TotalBookings: byStatus.Sum(x => x.Count),
            PendingBookings: CountOf(BookingStatus.Pending),
            ConfirmedBookings: CountOf(BookingStatus.Confirmed),
            CancelledBookings: CountOf(BookingStatus.Cancelled),
            SeatsSold: byStatus.Where(x => x.Status != BookingStatus.Cancelled).Sum(x => x.Seats),
            ConfirmedRevenue: RevenueOf(BookingStatus.Confirmed),
            PendingRevenue: RevenueOf(BookingStatus.Pending),
            ActiveTours: activeTours,
            RegisteredCustomers: customers,
            TopTours: topTours);
    }

    public async Task AddAsync(Booking booking, CancellationToken ct = default) =>
        await context.Bookings.AddAsync(booking, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesWithConcurrencyCheckAsync(ct);
}
