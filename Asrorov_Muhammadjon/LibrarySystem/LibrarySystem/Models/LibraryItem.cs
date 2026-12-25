namespace LibrarySystem;

/// <summary>Общая основа для всех изданий.</summary>
public abstract class LibraryItem : IEntity
{
    private string _title = string.Empty;

    protected LibraryItem(int id, string title, int year)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Номер должен быть больше нуля.");
        if (year < 1450 || year > DateTime.Today.Year)
            throw new ArgumentOutOfRangeException(nameof(year), "Неверный год издания.");
        Id = id;
        Title = title;
        Year = year;
    }

    public int Id { get; }

    public string Title
    {
        get => _title;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название не может быть пустым.");
            _title = value.Trim();
        }
    }

    public int Year { get; }
    public bool IsAvailable { get; private set; } = true;

    /// <summary>Тип издания для каталога.</summary>
    public abstract string Kind { get; }

    /// <summary>На сколько дней выдаётся издание.</summary>
    public abstract int LoanDays { get; }

    /// <summary>Сведения, которые отличаются у разных изданий.</summary>
    public abstract string Details { get; }

    internal void MarkIssued()
    {
        if (!IsAvailable)
            throw new ItemNotAvailableException(Title);
        IsAvailable = false;
    }

    internal void MarkReturned() => IsAvailable = true;

    public override string ToString()
    {
        var status = IsAvailable ? "доступна" : "выдана";
        return $"[{Id}] {Kind}: «{Title}», {Details}, {Year} г. ({status})";
    }
}
