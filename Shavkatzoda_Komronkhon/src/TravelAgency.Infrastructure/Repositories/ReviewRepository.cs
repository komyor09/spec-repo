using Microsoft.EntityFrameworkCore;
using TravelAgency.Application.Common;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Entities;
using TravelAgency.Infrastructure.Persistence;

namespace TravelAgency.Infrastructure.Repositories;

public sealed class ReviewRepository(TravelAgencyDbContext context) : IReviewRepository
{
    public Task<PagedResult<Review>> GetByTourAsync(Guid tourId, int page, int pageSize, CancellationToken ct = default) =>
        context.Reviews
            .AsNoTracking()
            .Where(r => r.TourId == tourId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToPagedResultAsync(page, pageSize, ct);

    public Task<bool> ExistsAsync(Guid tourId, Guid userId, CancellationToken ct = default) =>
        context.Reviews.AnyAsync(r => r.TourId == tourId && r.UserId == userId, ct);

    public async Task AddAsync(Review review, CancellationToken ct = default) =>
        await context.Reviews.AddAsync(review, ct);
}
