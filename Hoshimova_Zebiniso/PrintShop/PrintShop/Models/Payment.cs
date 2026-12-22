namespace PrintShop.Models;

/// <summary>
/// ОПЛАТА по заказу. Заказ можно оплачивать частями:
/// у одного заказа может быть несколько оплат.
/// </summary>
public class Payment
{
    private decimal _amount;

    public int Id { get; set; }

    /// <summary>Сумма оплаты. Должна быть больше нуля.</summary>
    public decimal Amount
    {
        get { return _amount; }
        set
        {
            if (value <= 0)
                throw new OrderValidationException("Сумма оплаты должна быть больше 0.");
            _amount = value;
        }
    }

    public DateTime PaidAt { get; set; } = DateTime.Now;
}
