namespace PrintShop.Models;

/// <summary>
/// БАННЕР. Наследник PrintProduct. Имеет свои свойства — ширину и высоту в метрах.
/// Цена = 300 сом за квадратный метр × площадь × тираж.
/// </summary>
public class Banner : PrintProduct
{
    private decimal _width = 1;
    private decimal _height = 1;

    /// <summary>Ширина в метрах (больше нуля).</summary>
    public decimal Width
    {
        get { return _width; }
        set
        {
            if (value <= 0)
                throw new OrderValidationException("Ширина баннера должна быть больше 0.");
            _width = value;
        }
    }

    /// <summary>Высота в метрах (больше нуля).</summary>
    public decimal Height
    {
        get { return _height; }
        set
        {
            if (value <= 0)
                throw new OrderValidationException("Высота баннера должна быть больше 0.");
            _height = value;
        }
    }

    public override string KindName => "Баннер";

    public override decimal GetPrice()
    {
        decimal area = Width * Height;   // площадь в м²
        return 300m * area * Quantity;
    }

    public override string Description => KindName + " " + Width.ToString("0.##") + "×" + Height.ToString("0.##") + " м, " + Quantity + " шт.";
}
