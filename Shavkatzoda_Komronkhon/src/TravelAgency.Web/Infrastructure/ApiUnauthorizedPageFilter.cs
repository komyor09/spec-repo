using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Infrastructure;

/// <summary>Если API отклонило токен (например, после смены роли), завершаем сессию и просим войти снова.</summary>
public sealed class ApiUnauthorizedPageFilter : IAsyncPageFilter
{
    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context) => Task.CompletedTask;

    public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        var executed = await next();
        if (executed.Exception is not ApiUnauthorizedException)
            return;

        executed.ExceptionHandled = true;
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
        executed.Result = new RedirectToPageResult("/Account/Login", new { returnUrl, expired = true });
    }
}
