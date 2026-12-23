namespace ClinicApp;

// Часы программы (тема 9.3: интерфейс скрывает, откуда берётся время).
// Всё, что зависит от «сейчас», спрашивает время здесь, а не у DateTime напрямую.
public interface IClock
{
    DateOnly Today { get; }

    DateTime Now { get; }
}

// Настоящие часы компьютера.
public sealed class SystemClock : IClock
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public DateTime Now => DateTime.Now;
}
