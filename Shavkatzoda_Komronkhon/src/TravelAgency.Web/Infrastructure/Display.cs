using System.Globalization;

namespace TravelAgency.Web.Infrastructure;

/// <summary>Форматирование значений для интерфейса (русская локаль, цены в USD).</summary>
public static class Display
{
    public static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

    public static string Price(decimal value) => "$" + value.ToString("#,0", Ru);

    public static string Date(DateTime? value) => value?.ToString("d MMMM yyyy", Ru) ?? "—";

    public static string ShortDate(DateTime? value) => value?.ToString("d MMM", Ru) ?? "—";

    public static string DateRange(DateTime? start, DateTime? end) =>
        start is null || end is null
            ? "—"
            : start.Value.Year == end.Value.Year
                ? $"{start.Value.ToString("d MMM", Ru)} — {end.Value.ToString("d MMM yyyy", Ru)}"
                : $"{Date(start)} — {Date(end)}";

    public static string DateTimeLocal(DateTime utc) => utc.ToLocalTime().ToString("d MMM yyyy, HH:mm", Ru);

    public static string Nights(int days) => Plural(days, "день", "дня", "дней");

    public static string Seats(int count) => Plural(count, "место", "места", "мест");

    public static string Reviews(int count) => Plural(count, "отзыв", "отзыва", "отзывов");

    public static string Plural(int n, string one, string few, string many)
    {
        var mod10 = Math.Abs(n) % 10;
        var mod100 = Math.Abs(n) % 100;
        var word = mod10 == 1 && mod100 != 11 ? one
            : mod10 is >= 2 and <= 4 && (mod100 < 12 || mod100 > 14) ? few
            : many;
        return $"{n.ToString("#,0", Ru)} {word}";
    }

    public static string Rating(double value) => value.ToString("0.0", Ru);

    public static string FileSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} Б",
        < 1024 * 1024 => $"{bytes / 1024d:0.#} КБ",
        _ => $"{bytes / 1024d / 1024d:0.#} МБ"
    };

    public static (string Text, string Css) BookingStatus(string status) => status switch
    {
        "Pending" => ("Ожидает подтверждения", "status-pending"),
        "Confirmed" => ("Подтверждена", "status-confirmed"),
        "Cancelled" => ("Отменена", "status-cancelled"),
        _ => (status, "status-pending")
    };

    public static string Role(string role) => role switch
    {
        "Customer" => "Клиент",
        "Agent" => "Агент",
        "Admin" => "Администратор",
        _ => role
    };

    public static string DocumentCategory(string category) => category switch
    {
        "BookingVoucher" => "Туристический ваучер",
        "Contract" => "Договор",
        "PassportScan" => "Скан паспорта",
        "FlightTicket" => "Авиабилет",
        _ => category
    };

    /// <summary>Детерминированный градиент-заглушка для тура без фото.</summary>
    public static string PlaceholderGradient(string seed)
    {
        string[] palettes =
        [
            "linear-gradient(135deg,#0f766e,#14b8a6)",
            "linear-gradient(135deg,#1d4ed8,#38bdf8)",
            "linear-gradient(135deg,#9333ea,#f472b6)",
            "linear-gradient(135deg,#ea580c,#facc15)",
            "linear-gradient(135deg,#0f172a,#475569)"
        ];
        var hash = seed.Aggregate(17, (acc, c) => unchecked(acc * 31 + c));
        return palettes[Math.Abs(hash % palettes.Length)];
    }
}
