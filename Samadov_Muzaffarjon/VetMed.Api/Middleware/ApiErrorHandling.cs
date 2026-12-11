using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using VetMed.Api.Models;

namespace VetMed.Api.Middleware;

// Единый формат JSON-ответа при ошибке API: { "error": "..." }
public sealed record ApiErrorResponse(string Error);

// Глобальный обработчик исключений для всего HTTP-конвейера ASP.NET Core.
// Переводит доменные ошибки (ClinicError -> 400/404/409) и непредвиденные сбои (500)
// в согласованный JSON с полем error без раскрытия внутренних технических деталей.
public sealed class ApiExceptionMiddleware
{
    public const string UnexpectedErrorMessage = "Внутренняя ошибка сервера. Попробуйте позже.";

    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionMiddleware> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiExceptionMiddleware(
        RequestDelegate next,
        ILogger<ApiExceptionMiddleware> logger,
        IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions> jsonOptions)
    {
        _next = next;
        _logger = logger;
        _jsonOptions = jsonOptions.Value.SerializerOptions;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogDebug("Запрос отменён клиентом: {Method} {Path}", context.Request.Method, context.Request.Path);
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 499;
            }
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
            {
                _logger.LogWarning(ex, "Ошибка после начала отправки ответа ({Method} {Path})",
                    context.Request.Method, context.Request.Path);
                throw;
            }

            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        int statusCode;
        string message;

        switch (ex)
        {
            case ClinicError clinicError:
                statusCode = clinicError.StatusCode;
                message = clinicError.Message;
                _logger.LogWarning("Ошибка бизнес-логики ({StatusCode}) {Method} {Path}: {Message}",
                    statusCode, context.Request.Method, context.Request.Path, message);
                break;

            case BadHttpRequestException badRequest:
                statusCode = StatusCodes.Status400BadRequest;
                message = "Некорректный формат HTTP-запроса";
                _logger.LogWarning(badRequest, "Некорректный HTTP-запрос {Method} {Path}",
                    context.Request.Method, context.Request.Path);
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                message = UnexpectedErrorMessage;
                _logger.LogError(ex, "Непредвиденная ошибка сервера при обработке {Method} {Path}",
                    context.Request.Method, context.Request.Path);
                break;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new ApiErrorResponse(message), _jsonOptions);
    }
}

// Преобразует ошибки автоматической проверки моделей [ApiController]
// из стандартного ValidationProblemDetails в единый формат { "error": "..." } (HTTP 400).
public static class ApiValidationErrorFormatter
{
    public static IActionResult CreateInvalidModelStateResponse(ActionContext context)
    {
        var message = BuildErrorMessage(context.ModelState);
        return new BadRequestObjectResult(new ApiErrorResponse(message));
    }

    public static string BuildErrorMessage(ModelStateDictionary modelState)
    {
        var messages = new List<string>();
        var hasTechnicalBindingError = false;
        var hasEmptyBodyError = false;

        foreach (var entry in modelState.Values)
        {
            foreach (var error in entry.Errors)
            {
                var raw = error.ErrorMessage?.Trim();

                if (string.IsNullOrWhiteSpace(raw))
                {
                    if (error.Exception != null)
                    {
                        hasTechnicalBindingError = true;
                    }
                    continue;
                }

                if (raw.Contains("A non-empty request body is required", StringComparison.OrdinalIgnoreCase) ||
                    (raw.Contains("field is required", StringComparison.OrdinalIgnoreCase) &&
                     raw.Contains("req", StringComparison.OrdinalIgnoreCase)))
                {
                    hasEmptyBodyError = true;
                    continue;
                }

                if (IsTechnicalModelError(raw, error.Exception))
                {
                    hasTechnicalBindingError = true;
                    continue;
                }

                if (!messages.Contains(raw, StringComparer.Ordinal))
                {
                    messages.Add(raw);
                }
            }
        }

        if (messages.Count > 0)
        {
            return string.Join("; ", messages);
        }

        if (hasEmptyBodyError)
        {
            return "Тело запроса не может быть пустым";
        }

        if (hasTechnicalBindingError)
        {
            return "Некорректный формат JSON или типов данных в запросе";
        }

        return "Некорректные данные запроса";
    }

    private static bool IsTechnicalModelError(string message, Exception? exception)
    {
        if (exception != null)
        {
            return true;
        }

        return message.Contains("System.", StringComparison.Ordinal)
            || message.Contains("Path: $", StringComparison.Ordinal)
            || message.Contains("LineNumber:", StringComparison.Ordinal)
            || message.Contains("BytePositionInLine:", StringComparison.Ordinal)
            || message.Contains("could not be converted", StringComparison.OrdinalIgnoreCase)
            || message.Contains("invalid start of a value", StringComparison.OrdinalIgnoreCase)
            || message.Contains("unexpected end when reading JSON", StringComparison.OrdinalIgnoreCase)
            || message.Contains("is not valid for", StringComparison.OrdinalIgnoreCase);
    }
}
