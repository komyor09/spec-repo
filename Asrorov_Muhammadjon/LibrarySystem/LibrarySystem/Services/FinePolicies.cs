namespace LibrarySystem;

/// <summary>Фиксированная сумма за каждый день просрочки.</summary>
public sealed class DailyFinePolicy(decimal perDay) : IFinePolicy
{
    public decimal Calculate(int overdueDays) => Math.Max(0, overdueDays) * perDay;
}

/// <summary>Декоратор: ограничивает штраф максимальной суммой.</summary>
public sealed class CappedFinePolicy(IFinePolicy inner, decimal maximum) : IFinePolicy
{
    public decimal Calculate(int overdueDays) => Math.Min(inner.Calculate(overdueDays), maximum);
}
