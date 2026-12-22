using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Infrastructure;

/// <summary>
/// BFF-сессия: JWT-токены API хранятся в зашифрованной auth-cookie (Data Protection) и
/// никогда не попадают в JavaScript браузера.
/// </summary>
public static class AuthSession
{
    public const string AccessTokenName = "access_token";
    public const string RefreshTokenName = "refresh_token";
    public const string ExpiresAtName = "expires_at";

    public const string StaffPolicy = "Staff";
    public const string AdminPolicy = "Admin";

    public static async Task SignInAsync(HttpContext httpContext, AuthResponse auth, bool isPersistent)
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, auth.UserId.ToString()),
            new Claim(ClaimTypes.Name, auth.FullName),
            new Claim(ClaimTypes.Email, auth.Email),
            new Claim(ClaimTypes.Role, auth.Role)
        ], CookieAuthenticationDefaults.AuthenticationScheme);

        var properties = new AuthenticationProperties { IsPersistent = isPersistent, AllowRefresh = true };
        StoreTokens(properties, auth);

        await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), properties);
    }

    public static void StoreTokens(AuthenticationProperties properties, AuthResponse auth) =>
        properties.StoreTokens(
        [
            new AuthenticationToken { Name = AccessTokenName, Value = auth.AccessToken },
            new AuthenticationToken { Name = RefreshTokenName, Value = auth.RefreshToken },
            new AuthenticationToken
            {
                Name = ExpiresAtName,
                Value = auth.AccessTokenExpiresAtUtc.ToString("o", CultureInfo.InvariantCulture)
            }
        ]);

    public static bool IsStaff(this ClaimsPrincipal user) => user.IsInRole("Agent") || user.IsInRole("Admin");

    public static string DisplayName(this ClaimsPrincipal user) => user.Identity?.Name ?? user.FindFirstValue(ClaimTypes.Email) ?? "Гость";
}
