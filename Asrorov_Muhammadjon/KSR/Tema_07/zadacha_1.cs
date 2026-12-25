var book = new Book();
Console.WriteLine($"Первая выдача: {book.Borrow()}");
Console.WriteLine($"Вторая выдача: {book.Borrow()}");

class Book
{
    public bool IsAvailable { get; private set; } = true;
    public bool Borrow()
    {
        if (!IsAvailable) return false;
        IsAvailable = false;
        return true;
    }
}
