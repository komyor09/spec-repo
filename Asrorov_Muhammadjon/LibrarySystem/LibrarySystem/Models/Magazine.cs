namespace LibrarySystem;

public sealed class Magazine(int id, string title, int year, int issue)
    : LibraryItem(id, title, year)
{
    public int Issue { get; } = issue;
    public override string Kind => "Журнал";
    public override int LoanDays => 7;
    public override string Details => $"выпуск №{Issue}";
}
