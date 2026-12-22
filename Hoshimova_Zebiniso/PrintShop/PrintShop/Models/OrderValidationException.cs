namespace PrintShop.Models;

/// <summary>
/// СОБСТВЕННЫЙ КЛАСС ИСКЛЮЧЕНИЯ. Наследник стандартного Exception.
/// Бросается, когда данные заказа нарушают правила типографии
/// (пустой заказ, оплата больше долга, выдача неоплаченного заказа и т.п.).
/// Окна ловят его через catch и показывают текст ошибки пользователю.
/// </summary>
public class OrderValidationException : Exception
{
    public OrderValidationException(string message) : base(message)
    {
    }
}
