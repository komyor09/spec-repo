var book = new Book();
book.Title = "Мастер и Маргарита";
book.Author = "М. Булгаков";
book.Print();

class Book
{
    public string Title = "";
    public string Author = "";
    public void Print() => Console.WriteLine($"{Title} — {Author}");
}
