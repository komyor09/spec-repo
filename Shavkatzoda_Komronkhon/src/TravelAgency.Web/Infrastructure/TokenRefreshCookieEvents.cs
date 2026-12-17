using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Infrastructure;

/// <summary>
/// Незаметно для пользователя обновляет access-токен через refresh-токен,
/// когда до его истечения остаётся меньше двух минут.
/// </summary>
public sealed class TokenRefreshCookieEvents(
    IHttpClientFactory httpClientFactory,
    ILoggerFactory loggerFactory,
    TimeProvider timeProvider) : CookieAuthenticationEvents
{
    public const string AnonymousClientName = "travelagency-api-anonymous";
    private static readonly TimeSpan RefreshThreshold = TimeSpan.FromMinutes(2);

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var expiresAtValue = context.Properties.GetTokenValue(AuthSession.ExpiresAtName);
        var refreshToken = context.Properties.GetTokenValue(AuthSession.RefreshTokenName);

        if (!DateTime.TryParse(expiresAtValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var expiresAt)
            || string.IsNullOrEmpty(refreshToken))
        {
            await RejectAsync(context);
            return;
        }

        if (expiresAt.ToUniversalTime() - timeProvider.GetUtcNow().UtcDateTime > RefreshThreshold)
            return;

        var api = new TravelAgencyApiClient(
            httpClientFactory.CreateClient(AnonymousClientName),
            loggerFactory.CreateLogger<TravelAgencyApiClient>());

        var refreshed = await api.RefreshAsync(refreshToken, context.HttpContext.RequestAborted);
        if (!refreshed.IsSuccess)
        {
            await RejectAsync(context);
            return;
        }

        AuthSession.StoreTokens(context.Properties, refreshed.Value!);
        context.ShouldRenew = true;
    }

    private static async Task RejectAsync(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
