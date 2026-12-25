var books = new List<string> { "Идиот", "Алхимик" };
books.Add("Шахнаме");
books.Remove("Алхимик");
foreach (var title in books)
    Console.WriteLine(title);
Console.WriteLine($"Всего: {books.Count}");
