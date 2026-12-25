string[] books = { "Чистый код", "Чистая архитектура", "Идиот" };
foreach (var book in books)
    if (book.Contains("чист", StringComparison.OrdinalIgnoreCase))
        Console.WriteLine(book);
