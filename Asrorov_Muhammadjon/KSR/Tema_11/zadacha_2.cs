var book = "Шахнаме";
var first = new Shelf("А");
var second = new Shelf("Б");
first.Books.Add(book);
first.Books.Remove(book);
second.Books.Add(book);
Console.WriteLine($"Полка {first.Code}: {first.Books.Count} книг");
Console.WriteLine($"Полка {second.Code}: {string.Join(", ", second.Books)}");

class Shelf(string code)
{
    public string Code { get; } = code;
    public List<string> Books { get; } = [];
}
