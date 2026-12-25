var books = new Store<string>();
books.Add("Идиот");
books.Add("Шахнаме");
var numbers = new Store<int>();
numbers.Add(101);
Console.WriteLine($"Книг: {books.Count}, первая: {books.First}");
Console.WriteLine($"Номеров: {numbers.Count}, первый: {numbers.First}");

class Store<T>
{
    private readonly List<T> _items = [];
    public void Add(T item) => _items.Add(item);
    public int Count => _items.Count;
    public T First => _items[0];
}
