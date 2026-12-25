var reader = new Reader();
foreach (var t in new[] { "Идиот", "Алхимик", "Шахнаме", "Ревизор" })
    Console.WriteLine($"{t}: {(reader.Take(t) ? "выдана" : "лимит")}");
Console.WriteLine($"На руках: {reader.Books.Count}");

class Reader
{
    private readonly List<string> _books = [];
    public IReadOnlyList<string> Books => _books;
    public bool Take(string title)
    {
        if (_books.Count >= 3) return false;
        _books.Add(title);
        return true;
    }
}
