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
/// ЗАКАЗ: клиент, список изделий (позиций), оплаты и текущий этап.
/// Реализует интерфейс IPriced — у заказа тоже есть цена.
/// КОМПОЗИЦИЯ: заказ "состоит из" позиций и оплат и сам управляет этими списками.
/// </summary>
public class Order : IPriced
{
    // Закрытые списки: снаружи их нельзя изменить напрямую, только через AddItem/AddPayment.
    private readonly List<PrintProduct> _items = new List<PrintProduct>();
    private readonly List<Payment> _payments = new List<Payment>();

    public Order(Customer customer)
    {
        Customer = customer;
    }

    public int Id { get; set; }

    public Customer Customer { get; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Статус. private set — снаружи его нельзя просто присвоить,
    /// изменить можно только методами NextStatus() и Cancel(), которые проверяют правила. ИНКАПСУЛЯЦИЯ.
    /// </summary>
    public OrderStatus Status { get; private set; } = OrderStatus.New;

    /// <summary>
    /// Позиции заказа. Тип элементов — базовый класс PrintProduct, а внутри лежат
    /// BusinessCard, Flyer или Banner (это и есть ПОЛИМОРФИЗМ).
    /// IReadOnlyList — список можно читать, но нельзя менять снаружи.
    /// </summary>
    public IReadOnlyList<PrintProduct> Items => _items;

    public IReadOnlyList<Payment> Payments => _payments;

    /// <summary>
    /// СОБЫТИЕ: срабатывает каждый раз, когда меняется статус заказа.
    /// Главное окно "подписывается" на него, сохраняет статус в базу и обновляет таблицу.
    /// </summary>
    public event Action<Order>? StatusChanged;

    /// <summary>Добавить изделие в заказ. Менять можно только новый заказ.</summary>
    public void AddItem(PrintProduct product)
    {
        if (Status != OrderStatus.New)
            throw new OrderValidationException("Менять состав можно только у нового заказа.");
        _items.Add(product);
    }

    /// <summary>Проверка перед сохранением: в заказе должно быть хотя бы одно изделие.</summary>
    public void Validate()
    {
        if (_items.Count == 0)
            throw new OrderValidationException("Добавьте в заказ хотя бы одно изделие.");
    }

    /// <summary>
    /// Цена заказа = сумма цен всех позиций (LINQ: Sum).
    /// Каждое изделие само знает, как посчитать свою цену.
    /// </summary>
    public decimal GetPrice()
    {
        return _items.Sum(item => item.GetPrice());
    }

    /// <summary>Сколько уже оплачено (сумма всех оплат).</summary>
    public decimal PaidAmount => _payments.Sum(payment => payment.Amount);

    /// <summary>Долг клиента = цена − оплачено.</summary>
    public decimal Debt => GetPrice() - PaidAmount;

    /// <summary>Принять оплату. Нельзя заплатить больше долга или за отменённый заказ.</summary>
    public void AddPayment(Payment payment)
    {
        if (Status == OrderStatus.Cancelled)
            throw new OrderValidationException("Отменённый заказ оплатить нельзя.");
        if (payment.Amount > Debt)
            throw new OrderValidationException("Сумма больше долга. Долг: " + Debt.ToString("N2") + " сом.");
        _payments.Add(payment);
    }

    // Свойства для показа в таблице заказов (столбцы gridOrders в MainForm):
    public string CustomerName => Customer.Name;
    public string ProductText => string.Join("; ", _items.Select(item => item.Description));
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
            ChangeStatus(OrderStatus.Printing);
        else if (Status == OrderStatus.Printing)
            ChangeStatus(OrderStatus.Ready);
        else if (Status == OrderStatus.Ready)
        {
            // Бизнес-правило: выдать клиенту можно только полностью оплаченный заказ.
            if (Debt > 0)
                throw new OrderValidationException("Нельзя выдать неоплаченный заказ. Долг: " + Debt.ToString("N2") + " сом.");
            ChangeStatus(OrderStatus.Issued);
        }
        else
            throw new OrderValidationException("Заказ уже завершён.");
    }

    /// <summary>Отмена — можно только пока заказ новый (ещё не начали печатать).</summary>
    public void Cancel()
    {
        if (Status != OrderStatus.New)
            throw new OrderValidationException("Отменить можно только новый заказ.");
        if (PaidAmount > 0)
            throw new OrderValidationException("По заказу уже есть оплата — отменить его нельзя.");
        ChangeStatus(OrderStatus.Cancelled);
    }

    /// <summary>Меняет статус и вызывает событие StatusChanged ("?." — только если есть подписчики).</summary>
    private void ChangeStatus(OrderStatus newStatus)
    {
        Status = newStatus;
        StatusChanged?.Invoke(this);
    }

    /// <summary>Установка статуса при чтении из базы данных (без проверок и без события).</summary>
    public void LoadStatus(OrderStatus status)
    {
        Status = status;
    }
}
