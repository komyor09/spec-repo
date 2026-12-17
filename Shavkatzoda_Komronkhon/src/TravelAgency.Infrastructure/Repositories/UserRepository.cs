using Microsoft.EntityFrameworkCore;
using TravelAgency.Application.Common;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Entities;
using TravelAgency.Infrastructure.Persistence;

namespace TravelAgency.Infrastructure.Repositories;

public sealed class UserRepository(TravelAgencyDbContext context) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default) =>
        context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

    public Task<User?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken ct = default) =>
        context.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshTokenHash, ct);

    public Task<PagedResult<User>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct = default)
    {
        var query = context.Users.AsNoTracking();

        if (search is not null)
        {
            var lowered = search.ToLower();
            query = query.Where(u => u.Email.Contains(lowered) || u.FullName.ToLower().Contains(lowered));
        }

        return query
            .OrderBy(u => u.Role == Domain.Enums.UserRole.Customer)
            .ThenBy(u => u.FullName)
            .ToPagedResultAsync(page, pageSize, ct);
    }

    public async Task AddAsync(User user, CancellationToken ct = default) =>
        await context.Users.AddAsync(user, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesWithConcurrencyCheckAsync(ct);
}
