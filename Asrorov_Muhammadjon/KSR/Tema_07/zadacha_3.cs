var book = new Book { Year = 2020 };
book.Year = 3000;
Console.WriteLine($"Год: {book.Year}");

class Book
{
    private int _year;
    public int Year
    {
        get => _year;
        set { if (value is >= 1450 and <= 2026) _year = value; }
    }
}
