var books = new List<Book>
    { new("Шахнаме", 2021), new("Идиот", 2018), new("C# 12", 2024) };
books.Sort();
foreach (var b in books)
    Console.WriteLine($"{b.Year}  {b.Title}");

record Book(string Title, int Year) : IComparable<Book>
{
    public int CompareTo(Book? other) => Year.CompareTo(other?.Year);
}
