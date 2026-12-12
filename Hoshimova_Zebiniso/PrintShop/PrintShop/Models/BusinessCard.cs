namespace PrintShop.Models;

/// <summary>
/// ВИЗИТКИ. Наследник PrintProduct.
/// Цена = 0,50 сом за одну визитку × тираж.
/// </summary>
public class BusinessCard : PrintProduct
{
    public override string KindName => "Визитки";

    public override decimal GetPrice()
    {
        return 0.50m * Quantity;
    }
}
