var book = new Book("Идиот", "Достоевский");
var magazine = new Magazine("Хакер", 3);
Console.WriteLine($"{book.Title} — {book.Author}");
Console.WriteLine($"{magazine.Title}, №{magazine.Issue}");

class Item(string title) { public string Title { get; } = title; }
class Book(string title, string author) : Item(title)
{ public string Author { get; } = author; }
class Magazine(string title, int issue) : Item(title)
{ public int Issue { get; } = issue; }
