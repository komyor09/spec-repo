var issued = new DateOnly(2026, 12, 25);
Console.WriteLine($"Книга:  {DueDate(issued):dd.MM.yyyy}");
Console.WriteLine($"Журнал: {DueDate(issued, 7):dd.MM.yyyy}");

static DateOnly DueDate(DateOnly from, int days = 14) => from.AddDays(days);
