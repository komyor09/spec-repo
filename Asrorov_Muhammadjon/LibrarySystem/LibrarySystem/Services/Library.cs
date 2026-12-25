namespace LibrarySystem;

/// <summary>Сценарии работы библиотеки: выдача, возврат, поиск.</summary>
public sealed class Library(IFinePolicy finePolicy)
{
    private readonly List<Loan> _loans = [];

    public Repository<LibraryItem> Items { get; } = new("Издание");
    public Repository<Reader> Readers { get; } = new("Читатель");
    public IReadOnlyList<Loan> Loans => _loans;

    /// <summary>Сообщает подписчикам о выдаче и возврате.</summary>
    public event Action<string>? Changed;

    public Loan Issue(int itemId, int readerId, DateOnly date)
    {
        var item = Items.Get(itemId);
        var reader = Readers.Get(readerId);
        reader.Take(item);

        var loan = new Loan(item, reader, date);
        _loans.Add(loan);
        Changed?.Invoke($"Выдано: «{item.Title}» — {reader.FullName}, вернуть до {loan.DueOn:dd.MM.yyyy}");
        return loan;
    }

    public decimal Return(int itemId, int readerId, DateOnly date)
    {
        var loan = _loans.FirstOrDefault(
                       l => l.IsActive && l.Item.Id == itemId && l.Reader.Id == readerId)
                   ?? throw new LibraryException("Такой выдачи нет.");

        loan.Close(date);
        loan.Reader.GiveBack(loan.Item);

        var fine = finePolicy.Calculate(loan.OverdueDays(date));
        Changed?.Invoke($"Возвращено: «{loan.Item.Title}», штраф {fine:0.00} сомони");
        return fine;
    }

    public IEnumerable<LibraryItem> Search(string text) =>
        Items.All.Where(i =>
            i.Title.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            i.Details.Contains(text, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Loan> Overdue(DateOnly today) =>
        _loans.Where(l => l.IsActive && l.OverdueDays(today) > 0)
              .OrderByDescending(l => l.OverdueDays(today));

    public decimal FineFor(Loan loan, DateOnly today) => finePolicy.Calculate(loan.OverdueDays(today));

    public IEnumerable<(string Kind, int Total, int Available)> Statistics() =>
        Items.All.GroupBy(i => i.Kind)
                 .Select(g => (g.Key, g.Count(), g.Count(i => i.IsAvailable)));

    /// <summary>Восстанавливает выдачу из файла без сообщений.</summary>
    internal void Restore(int itemId, int readerId, DateOnly issuedOn, DateOnly? returnedOn)
    {
        var item = Items.Get(itemId);
        var reader = Readers.Get(readerId);
        var loan = new Loan(item, reader, issuedOn);

        if (returnedOn is { } date)
            loan.Close(date);
        else
            reader.Take(item);

        _loans.Add(loan);
    }
}
