var a = new Copy("Идиот");
var b = new Copy("Алхимик");
Console.WriteLine($"{a.Number}: {a.Title}");
Console.WriteLine($"{b.Number}: {b.Title}");

class Copy(string title)
{
    private static int _last = 1000;
    public int Number { get; } = ++_last;
    public string Title { get; } = title;
}
