var reader = new Reader("Мадина");
reader.Card.Add("Идиот");
reader.Card.Add("Алхимик");
reader.Show();

class Card
{
    private readonly List<string> _history = [];
    public void Add(string t) => _history.Add(t);
    public string Text() => string.Join(", ", _history);
}
class Reader(string name)
{
    public Card Card { get; } = new();
    public void Show() => Console.WriteLine($"{name}: {Card.Text()}");
}
