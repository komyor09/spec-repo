namespace LibrarySystem;

public class Book(int id, string title, int year, string author)
    : LibraryItem(id, title, year)
{
    public string Author { get; } = author;
    public override string Kind => "Книга";
    public override int LoanDays => 14;
    public override string Details => Author;
}
