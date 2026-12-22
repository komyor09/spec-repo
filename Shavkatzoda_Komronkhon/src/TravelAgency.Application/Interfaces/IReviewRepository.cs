using TravelAgency.Application.Common;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Application.Interfaces;

public interface IReviewRepository
{
    Task<PagedResult<Review>> GetByTourAsync(Guid tourId, int page, int pageSize, CancellationToken ct = default);

    Task<bool> ExistsAsync(Guid tourId, Guid userId, CancellationToken ct = default);

    Task AddAsync(Review review, CancellationToken ct = default);
}
