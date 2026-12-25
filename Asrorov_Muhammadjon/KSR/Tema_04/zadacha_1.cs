Console.WriteLine($"3 дня: {Fine(3)}");
Console.WriteLine($"0 дней: {Fine(0)}");
Console.WriteLine($"100 дней: {Fine(100)}");

static decimal Fine(int days) => Math.Min(days * 1.5m, 50m);
