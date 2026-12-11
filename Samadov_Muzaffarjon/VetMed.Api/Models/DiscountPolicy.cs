namespace VetMed.Api.Models;

// ПРИНЦИП ООП: Интерфейс и Полиморфизм (паттерн «Стратегия»).
// Все классы скидок реализуют один и тот же контракт IDiscountPolicy,
// но считают итоговую сумму по-разному.
public interface IDiscountPolicy
{
    string TierName { get; }
    int DiscountPercent { get; }
    decimal CalculateTotal(decimal rawPrice);
}

public class StandardDiscount : IDiscountPolicy
{
    public string TierName => "Стандарт";
    public int DiscountPercent => 0;

    public decimal CalculateTotal(decimal rawPrice)
    {
        if (rawPrice < 0) return 0;
        return Math.Round(rawPrice, 0);
    }
}

public class CarePlusDiscount : IDiscountPolicy
{
    public string TierName => "Забота+";
    public int DiscountPercent => 5;

    public decimal CalculateTotal(decimal rawPrice)
    {
        if (rawPrice < 0) return 0;
        return Math.Round(rawPrice * 0.95m, 0);
    }
}

public class VipDiscount : IDiscountPolicy
{
    public string TierName => "VIP-полис";
    public int DiscountPercent => 10;

    public decimal CalculateTotal(decimal rawPrice)
    {
        if (rawPrice < 0) return 0;
        return Math.Round(rawPrice * 0.90m, 0);
    }
}

public static class DiscountFactory
{
    public static IDiscountPolicy GetByTier(string? loyaltyTier)
    {
        if (loyaltyTier == "VIP-полис")
        {
            return new VipDiscount();
        }

        if (loyaltyTier == "Забота+")
        {
            return new CarePlusDiscount();
        }

        return new StandardDiscount();
    }
}
