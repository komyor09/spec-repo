namespace LibrarySystem;

/// <summary>Одна выдача: кто, что и когда взял.</summary>
public sealed class Loan(LibraryItem item, Reader reader, DateOnly issuedOn)
{
    public LibraryItem Item { get; } = item;
    public Reader Reader { get; } = reader;
    public DateOnly IssuedOn { get; } = issuedOn;
    public DateOnly DueOn => IssuedOn.AddDays(Item.LoanDays);
    public DateOnly? ReturnedOn { get; private set; }
    public bool IsActive => ReturnedOn is null;

    public int OverdueDays(DateOnly today) =>
        Math.Max(0, (ReturnedOn ?? today).DayNumber - DueOn.DayNumber);

    internal void Close(DateOnly date)
    {
        if (date < IssuedOn)
            throw new LibraryException("Дата возврата раньше даты выдачи.");
        ReturnedOn = date;
    }
}
