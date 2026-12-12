namespace PrintShop.Models;

/// <summary>
/// ИНТЕРФЕЙС — "договор": любой класс, который его реализует,
/// ОБЯЗАН уметь посчитать свою цену (иметь метод GetPrice).
///
/// Его реализуют:
///   • PrintProduct — цена изделия;
///   • Order        — цена заказа.
/// </summary>
public interface IPriced
{
    decimal GetPrice();
}
