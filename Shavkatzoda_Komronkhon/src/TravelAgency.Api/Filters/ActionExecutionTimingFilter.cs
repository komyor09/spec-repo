using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TravelAgency.Api.Filters;

/// <summary>Добавляет заголовок X-Action-Time-Ms и логирует время выполнения действия контроллера.</summary>
public sealed class ActionExecutionTimingFilter(ILogger<ActionExecutionTimingFilter> logger) : IAsyncActionFilter
{
    public const string HeaderName = "X-Action-Time-Ms";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();
        var resultContext = await next();
        stopwatch.Stop();

        context.HttpContext.Response.Headers[HeaderName] = stopwatch.ElapsedMilliseconds.ToString();

        if (resultContext.Exception is null)
        {
            logger.LogDebug(
                "Action {Action} completed in {ElapsedMs} ms",
                context.ActionDescriptor.DisplayName,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
