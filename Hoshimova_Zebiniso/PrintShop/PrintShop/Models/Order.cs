namespace PrintShop.Models;

/// <summary>Статусы заказа (перечисление — набор именованных констант).</summary>
public enum OrderStatus
{
    New,       // 0 — Новый
    Printing,  // 1 — В печати
    Ready,     // 2 — Готов
    Issued,    // 3 — Выдан клиенту
    Cancelled  // 4 — Отменён
}

/// <summary>
/// ЗАКАЗ: какой клиент, какое изделие и на каком этапе заказ сейчас.
/// Реализует интерфейс IPriced — у заказа тоже есть цена.
/// </summary>
public class Order : IPriced
{
    public Order(Customer customer, PrintProduct product)
    {
        Customer = customer;
        Product = product;
    }

    public int Id { get; set; }

    public Customer Customer { get; }

    /// <summary>
    /// Изделие. Тип — базовый класс PrintProduct, а внутри лежит
    /// BusinessCard, Flyer или Banner (это и есть ПОЛИМОРФИЗМ).
    /// </summary>
    public PrintProduct Product { get; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Статус. private set — снаружи его нельзя просто присвоить,
    /// изменить можно только методами NextStatus() и Cancel(), которые проверяют правила. ИНКАПСУЛЯЦИЯ.
    /// </summary>
    public OrderStatus Status { get; private set; } = OrderStatus.New;

    /// <summary>Цена заказа = цена изделия. Изделие само знает, как посчитать свою цену.</summary>
    public decimal GetPrice()
    {
        return Product.GetPrice();
    }

    // Свойства для показа в таблице (Binding в MainWindow.xaml):
    public string CustomerName => Customer.Name;
    public string ProductText => Product.Description;
    public decimal Price => GetPrice();

    /// <summary>Статус по-русски.</summary>
    public string StatusName
    {
        get
        {
            switch (Status)
            {
                case OrderStatus.New: return "Новый";
                case OrderStatus.Printing: return "В печати";
                case OrderStatus.Ready: return "Готов";
                case OrderStatus.Issued: return "Выдан";
                default: return "Отменён";
            }
        }
    }

    /// <summary>Переход к следующему этапу: Новый → В печати → Готов → Выдан.</summary>
    public void NextStatus()
    {
        if (Status == OrderStatus.New)
            Status = OrderStatus.Printing;
        else if (Status == OrderStatus.Printing)
            Status = OrderStatus.Ready;
        else if (Status == OrderStatus.Ready)
            Status = OrderStatus.Issued;
        else
            throw new InvalidOperationException("Заказ уже завершён.");
    }

    /// <summary>Отмена — можно только пока заказ новый (ещё не начали печатать).</summary>
    public void Cancel()
    {
        if (Status != OrderStatus.New)
            throw new InvalidOperationException("Отменить можно только новый заказ.");
        Status = OrderStatus.Cancelled;
    }

    /// <summary>Установка статуса при чтении из базы данных (без проверок).</summary>
    public void LoadStatus(OrderStatus status)
    {
        Status = status;
    }
}
