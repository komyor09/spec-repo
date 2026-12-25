foreach (var title in new[] { "Шахнаме", " " })
{
    try
    {
        var book = new Book(title);
        Console.WriteLine($"Создана: {book.Title}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}

class Book(string title)
{
    public string Title { get; } = string.IsNullOrWhiteSpace(title)
        ? throw new ArgumentException("название пустое")
        : title;
}
