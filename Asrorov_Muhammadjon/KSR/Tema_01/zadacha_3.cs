var first = new Reader { Name = "Асроров М.", Books = 2 };
var second = new Reader { Name = "Каримов А.", Books = 0 };
first.Info();
second.Info();

class Reader
{
    public string Name = "";
    public int Books;
    public void Info() => Console.WriteLine($"{Name}: книг на руках {Books}");
}
