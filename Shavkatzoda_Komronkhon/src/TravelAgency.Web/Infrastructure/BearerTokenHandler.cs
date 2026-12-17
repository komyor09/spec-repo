using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;

namespace TravelAgency.Web.Infrastructure;

/// <summary>Добавляет access-токен текущего пользователя к запросам в API.</summary>
public sealed class BearerTokenHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext?.User.Identity?.IsAuthenticated == true && request.Headers.Authorization is null)
        {
            var token = await httpContext.GetTokenAsync(AuthSession.AccessTokenName);
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
