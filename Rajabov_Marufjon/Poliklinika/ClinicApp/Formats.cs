namespace ClinicApp;

// Короткие методы оформления: каждый решает одну задачу (тема 4.1 «декомпозиция»).
// Формы только показывают текст, а не собирают его по кусочкам.
public static class Formats
{
    // Тексты статусов записи — одни и те же в таблице, в статистике и в цветах.
    public const string StatusPlanned = "запланирована";
    public const string StatusCompleted = "приём прошёл";
    public const string StatusCancelled = "отменена";

    // Статус понятным текстом (тема 2.3).
    public static string Status(AppointmentStatus status) => status switch
    {
        AppointmentStatus.Planned => StatusPlanned,
        AppointmentStatus.Completed => StatusCompleted,
        AppointmentStatus.Cancelled => StatusCancelled,
        _ => ""
    };

    // Цена: 1500 → «1 500 руб.»
    public static string Price(decimal value) => new Money(value).ToString();

    // Дата: 24.12.2026
    public static string Date(DateOnly date) => date.ToString("dd.MM.yyyy");

    // Время приёма: 9 → «9:00»
    public static string Slot(int hour) => hour + ":00";

    // «Сегодня» / «Завтра» / обычная дата.
    public static string Day(DateOnly date, IClock clock)
    {
        if (date == clock.Today)
        {
            return "Сегодня";
        }

        if (date == clock.Today.AddDays(1))
        {
            return "Завтра";
        }

        return Date(date);
    }

    // Короткое имя: «Иванов Иван Иванович» → («Иванов», «И. И.»).
    // Метод возвращает сразу два значения — кортеж (тема 4.3).
    public static (string Surname, string Initials) ShortName(string fullName)
    {
        string[] parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return ("", "");
        }

        string surname = parts[0];
        string initials = string.Join(" ", parts.Skip(1).Select(part => part[0] + "."));
        return (surname, initials);
    }

    // Склонение слова по числу (тема 2.2: операторы %, сравнения, && и ?:).
    // Plural(1, "запись", "записи", "записей") → «запись»
    // Plural(2, ...) → «записи», Plural(5, ...) → «записей», Plural(11, ...) → «записей».
    public static string Plural(int count, string one, string few, string many)
    {
        int mod100 = Math.Abs(count) % 100;
        int mod10 = mod100 % 10;

        if (mod100 >= 11 && mod100 <= 14)
        {
            return many;
        }

        if (mod10 == 1)
        {
            return one;
        }

        return mod10 >= 2 && mod10 <= 4 ? few : many;
    }
}
