using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using TravelAgency.Application.Common;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public const string RoleClaimType = "role";
    public const string NameClaimType = JwtRegisteredClaimNames.Name;

    public static Guid GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id)
            ? id
            : throw new InvalidOperationException("В токене отсутствует идентификатор пользователя.");

    public static RequestingUser ToRequestingUser(this ClaimsPrincipal principal)
    {
        var role = Enum.TryParse<UserRole>(principal.FindFirstValue(RoleClaimType), out var parsed)
            ? parsed
            : UserRole.Customer;

        return new RequestingUser(
            principal.GetUserId(),
            principal.FindFirstValue(JwtRegisteredClaimNames.Email) ?? string.Empty,
            principal.FindFirstValue(NameClaimType) ?? string.Empty,
            role);
    }

    public static bool IsStaff(this ClaimsPrincipal principal) =>
        principal.IsInRole(nameof(UserRole.Agent)) || principal.IsInRole(nameof(UserRole.Admin));
}
