var book = new Book("Идиот");
var reader = new Reader("Асроров М.");
var loan = new Loan(book, reader, new DateOnly(2026, 12, 25));
Console.WriteLine($"{loan.Reader.Name} взял «{loan.Book.Title}»");
Console.WriteLine($"Вернуть до {loan.Date.AddDays(14):dd.MM.yyyy}");

record Book(string Title);
record Reader(string Name);
record Loan(Book Book, Reader Reader, DateOnly Date);
