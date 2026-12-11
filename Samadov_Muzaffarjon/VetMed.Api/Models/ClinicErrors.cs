namespace VetMed.Api.Models;

// Базовый класс для всех ошибок нашей клиники (Наследование от стандартного Exception)
public abstract class ClinicError : Exception
{
    public int StatusCode { get; }

    protected ClinicError(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}

// 400 — Ошибка в данных (например, пустое имя или не хватает лекарства на складе)
public class ValidationError : ClinicError
{
    public ValidationError(string message) : base(message, 400)
    {
    }
}

// 404 — Объект не найден (например, нет такого питомца или врача)
public class NotFoundError : ClinicError
{
    public NotFoundError(string message) : base(message, 404)
    {
    }
}

// 409 — Конфликт (например, врач уже занят на это время)
public class ConflictError : ClinicError
{
    public ConflictError(string message) : base(message, 409)
    {
    }
}
