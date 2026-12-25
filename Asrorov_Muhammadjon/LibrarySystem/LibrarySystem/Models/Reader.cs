namespace LibrarySystem;

public abstract class Reader(int id, string fullName) : Person(id, fullName)
{
    private readonly List<LibraryItem> _borrowed = [];

    public IReadOnlyList<LibraryItem> Borrowed => _borrowed;

    public abstract string Category { get; }
    public abstract int MaxItems { get; }

    internal void Take(LibraryItem item)
    {
        if (_borrowed.Count >= MaxItems)
            throw new LoanLimitException(FullName, MaxItems);
        item.MarkIssued();
        _borrowed.Add(item);
    }

    internal void GiveBack(LibraryItem item)
    {
        if (!_borrowed.Remove(item))
            throw new LibraryException($"{FullName} не брал(а) «{item.Title}».");
        item.MarkReturned();
    }

    public override string ToString() =>
        $"[{Id}] {FullName}, {Category} (на руках: {_borrowed.Count} из {MaxItems})";
}

public sealed class StudentReader(int id, string fullName) : Reader(id, fullName)
{
    public override string Category => "студент";
    public override int MaxItems => 3;
}

public sealed class TeacherReader(int id, string fullName) : Reader(id, fullName)
{
    public override string Category => "преподаватель";
    public override int MaxItems => 10;
}
