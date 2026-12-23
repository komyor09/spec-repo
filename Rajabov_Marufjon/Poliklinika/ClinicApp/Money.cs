namespace ClinicApp;

// Денежная сумма (тема 8.3: перегрузка операторов).
// record сам даёт сравнение и печать, а операторы позволяют писать привычно:
//   сумма1 + сумма2  — сложить выручку
//   выручка1 > выручка2 — сравнить, кто больше.
public readonly record struct Money(decimal Amount)
{
    public static Money operator +(Money left, Money right) =>
        new Money(left.Amount + right.Amount);

    public static bool operator >(Money left, Money right) =>
        left.Amount > right.Amount;

    // Пара < нужна компилятору: операторы сравнения объявляются только вдвоём.
    public static bool operator <(Money left, Money right) =>
        left.Amount < right.Amount;

    // 1500 → «1 500 руб.»
    public override string ToString() => Amount.ToString("#,##0") + " руб.";
}
