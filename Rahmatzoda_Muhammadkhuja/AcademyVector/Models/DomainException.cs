namespace AcademyVector.Models;

/// <summary>
/// Ошибка бизнес-правила (неверные данные, повторная запись, конфликт расписания и т.п.).
/// Меню ловит её и показывает пользователю текст ошибки.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
