IFine plain = new Daily();
IFine capped = new Capped(plain, 50);
Console.WriteLine($"Без ограничения: {plain.Calculate(60)}");
Console.WriteLine($"С ограничением: {capped.Calculate(60)}");

interface IFine { decimal Calculate(int days); }
class Daily : IFine
{ public decimal Calculate(int days) => days * 1.5m; }
class Capped(IFine inner, decimal max) : IFine
{ public decimal Calculate(int days) => Math.Min(inner.Calculate(days), max); }
