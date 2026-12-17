using TravelAgency.Application.Common;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Common;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Application.Users;

public sealed record UserResponse(Guid Id, string FullName, string Email, string Role, DateTime CreatedAtUtc);

public sealed record ChangeUserRoleRequest(string Role);

public interface IUserApplicationService
{
    Task<PagedResult<UserResponse>> SearchAsync(string? search, int? page, int? pageSize, CancellationToken ct = default);
    Task<Result<UserResponse>> ChangeRoleAsync(Guid userId, ChangeUserRoleRequest request, RequestingUser admin, CancellationToken ct = default);
}

public sealed class UserApplicationService(IUserRepository userRepository) : IUserApplicationService
{
    public async Task<PagedResult<UserResponse>> SearchAsync(string? search, int? page, int? pageSize, CancellationToken ct = default)
    {
        var (p, size) = Paging.Normalize(page, pageSize);
        var users = await userRepository.SearchAsync(string.IsNullOrWhiteSpace(search) ? null : search.Trim(), p, size, ct);
        return users.Map(ToResponse);
    }

    public async Task<Result<UserResponse>> ChangeRoleAsync(
        Guid userId,
        ChangeUserRoleRequest request,
        RequestingUser admin,
        CancellationToken ct = default)
    {
        if (!Enum.TryParse<UserRole>(request.Role, ignoreCase: true, out var role) || !Enum.IsDefined(role))
            return Error.Validation("User.InvalidRole", "Допустимые роли: Customer, Agent, Admin.");

        if (userId == admin.Id)
            return Error.Conflict("User.CannotChangeOwnRole", "Нельзя изменить роль собственной учётной записи.");

        var user = await userRepository.GetByIdAsync(userId, ct);
        if (user is null)
            return Error.NotFound("User.NotFound", "Пользователь не найден.");

        user.ChangeRole(role);
        // Сбрасываем refresh-токен, чтобы новые права вступили в силу при следующем входе.
        user.RevokeRefreshToken();
        await userRepository.SaveChangesAsync(ct);

        return ToResponse(user);
    }

    private static UserResponse ToResponse(User u) => new(u.Id, u.FullName, u.Email, u.Role.ToString(), u.CreatedAtUtc);
}
