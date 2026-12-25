var book = new Book("Шахнаме", "Фирдоуси", 2021);
Console.WriteLine(book);

class Book(string title, string author, int year)
{
    public string Title { get; } = title;
    public string Author { get; } = author;
    public int Year { get; } = year;
    public override string ToString() => $"{Title}, {Author}, {Year} г.";
}
