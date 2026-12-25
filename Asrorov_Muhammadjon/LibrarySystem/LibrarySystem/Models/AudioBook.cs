namespace LibrarySystem;

/// <summary>Аудиокнига — это книга, у которой есть длительность.</summary>
public sealed class AudioBook(int id, string title, int year, string author, int minutes)
    : Book(id, title, year, author)
{
    public int Minutes { get; } = minutes;
    public override string Kind => "Аудиокнига";
    public override int LoanDays => 10;
    public override string Details => $"{Author}, {Minutes / 60} ч {Minutes % 60} мин";
}
