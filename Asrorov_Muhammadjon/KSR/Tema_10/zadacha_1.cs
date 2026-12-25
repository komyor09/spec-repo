Item[] items = { new Book("Идиот"), new Magazine("Хакер") };
foreach (var i in items) i.Print();

abstract class Item(string title)
{
    public abstract string Kind { get; }
    public void Print() => Console.WriteLine($"{Kind}: {title}");
}
class Book(string t) : Item(t) { public override string Kind => "Книга"; }
class Magazine(string t) : Item(t) { public override string Kind => "Журнал"; }
