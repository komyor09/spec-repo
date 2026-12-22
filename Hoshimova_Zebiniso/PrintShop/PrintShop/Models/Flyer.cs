namespace PrintShop.Models;

/// <summary>
/// ЛИСТОВКИ. Наследник PrintProduct. Имеет своё свойство — формат бумаги.
/// Цена одной листовки зависит от формата: A6 — 1 сом, A5 — 2 сом, A4 — 3 сом.
/// </summary>
public class Flyer : PrintProduct
{
    private string _format = "A4";

    /// <summary>Формат листовки. Можно только A4, A5 или A6.</summary>
    public string Format
    {
        get { return _format; }
        set
        {
            if (value != "A4" && value != "A5" && value != "A6")
                throw new OrderValidationException("Формат листовки может быть только A4, A5 или A6.");
            _format = value;
        }
    }

    public override string KindName => "Листовки";

    public override decimal GetPrice()
    {
        decimal pricePerOne;
        if (Format == "A6")
            pricePerOne = 1m;
        else if (Format == "A5")
            pricePerOne = 2m;
        else
            pricePerOne = 3m;   // A4

        return pricePerOne * Quantity;
    }

    // Переопределяем описание: добавляем формат.
    public override string Description => KindName + " " + Format + ", " + Quantity + " шт.";
}
