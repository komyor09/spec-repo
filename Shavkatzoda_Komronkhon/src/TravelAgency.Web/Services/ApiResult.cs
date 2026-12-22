using System.Net;

namespace TravelAgency.Web.Services;

/// <summary>Результат вызова API: значение или понятное пользователю сообщение об ошибке.</summary>
public sealed class ApiResult<T>
{
    private ApiResult(T? value, string? error, string? errorCode, HttpStatusCode statusCode)
    {
        Value = value;
        Error = error;
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    public T? Value { get; }
    public string? Error { get; }
    public string? ErrorCode { get; }
    public HttpStatusCode StatusCode { get; }

    public bool IsSuccess => Error is null;
    public bool IsNotFound => StatusCode == HttpStatusCode.NotFound;

    public static ApiResult<T> Success(T value, HttpStatusCode statusCode = HttpStatusCode.OK) => new(value, null, null, statusCode);

    public static ApiResult<T> Failure(string error, HttpStatusCode statusCode, string? code = null) => new(default, error, code, statusCode);
}

/// <summary>API отклонило токен (истёк или отозван) — пользователя нужно отправить на повторный вход.</summary>
public sealed class ApiUnauthorizedException() : Exception("Сессия истекла. Войдите снова.");
