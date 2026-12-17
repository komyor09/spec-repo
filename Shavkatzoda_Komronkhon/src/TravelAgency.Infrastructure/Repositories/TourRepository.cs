using Microsoft.EntityFrameworkCore;
using TravelAgency.Application.Common;
using TravelAgency.Application.Interfaces;
using TravelAgency.Application.Tours;
using TravelAgency.Domain.Entities;
using TravelAgency.Infrastructure.Persistence;

namespace TravelAgency.Infrastructure.Repositories;

public sealed class TourRepository(TravelAgencyDbContext context) : ITourRepository
{
    public Task<Tour?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.Tours.FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<PagedResult<Tour>> SearchAsync(TourSearchCriteria criteria, CancellationToken ct = default)
    {
        var query = context.Tours.AsNoTracking();

        if (!criteria.IncludeInactive)
            query = query.Where(t => t.IsActive);

        if (criteria.NotStartedBeforeUtc is { } now)
            query = query.Where(t => t.StartDate > now);

        if (criteria.Search is { } search)
        {
            if (context.Database.IsRelational())
            {
                var pattern = search.ToLikePattern();
                query = query.Where(t =>
                    EF.Functions.Like(t.Title, pattern)
                    || EF.Functions.Like(t.Destination, pattern)
                    || EF.Functions.Like(t.Description, pattern));
            }
            else
            {
                var lowered = search.ToLower();
                query = query.Where(t =>
                    t.Title.ToLower().Contains(lowered)
                    || t.Destination.ToLower().Contains(lowered)
                    || t.Description.ToLower().Contains(lowered));
            }
        }

        if (criteria.Destination is { } destination)
            query = query.Where(t => t.Destination == destination);

        if (criteria.MinPrice is { } minPrice)
            query = query.Where(t => t.Price >= minPrice);

        if (criteria.MaxPrice is { } maxPrice)
            query = query.Where(t => t.Price <= maxPrice);

        if (criteria.StartFrom is { } from)
            query = query.Where(t => t.StartDate >= from);

        if (criteria.StartTo is { } to)
            query = query.Where(t => t.StartDate < to.Date.AddDays(1));

        if (criteria.MinSeats is { } minSeats)
            query = query.Where(t => t.AvailableSeats >= minSeats);

        query = criteria.SortBy switch
        {
            TourSortBy.PriceAsc => query.OrderBy(t => t.Price).ThenBy(t => t.StartDate),
            TourSortBy.PriceDesc => query.OrderByDescending(t => t.Price).ThenBy(t => t.StartDate),
            TourSortBy.Rating => query.OrderByDescending(t => t.AverageRating).ThenByDescending(t => t.ReviewsCount),
            TourSortBy.Title => query.OrderBy(t => t.Title),
            _ => query.OrderBy(t => t.StartDate).ThenBy(t => t.Title)
        };

        return query.ToPagedResultAsync(criteria.Page, criteria.PageSize, ct);
    }

    public async Task<IReadOnlyList<string>> GetDestinationsAsync(CancellationToken ct = default) =>
        await context.Tours
            .AsNoTracking()
            .Where(t => t.IsActive)
            .Select(t => t.Destination)
            .Distinct()
            .OrderBy(d => d)
            .ToListAsync(ct);

    public async Task AddAsync(Tour tour, CancellationToken ct = default)
    {
        await context.Tours.AddAsync(tour, ct);
        await context.SaveChangesWithConcurrencyCheckAsync(ct);
    }

    public async Task UpdateAsync(Tour tour, CancellationToken ct = default)
    {
        if (context.Entry(tour).State == EntityState.Detached)
            context.Tours.Update(tour);

        await context.SaveChangesWithConcurrencyCheckAsync(ct);
    }
}
