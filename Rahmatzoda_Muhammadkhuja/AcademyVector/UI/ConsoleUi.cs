using System.Globalization;

namespace AcademyVector.UI;

/// <summary>Вспомогательные методы ввода/вывода в консоли.</summary>
public static class ConsoleUi
{
    public static string ReadText(string prompt, bool allowEmpty = false)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine()?.Trim() ?? string.Empty;
            if (allowEmpty || value.Length > 0)
                return value;

            Warn("Поле не может быть пустым.");
        }
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value) && value >= min && value <= max)
                return value;

            Warn($"Введите целое число от {min} до {max}.");
        }
    }

    public static DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (DateTime.TryParseExact(Console.ReadLine()?.Trim(), "dd.MM.yyyy HH:mm",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var value))
                return value;

            Warn("Формат: дд.мм.гггг чч:мм, например 20.12.2026 15:00");
        }
    }

    public static bool ReadYesNo(string prompt)
    {
        Console.Write($"{prompt} (1 — да, 2 — нет): ");
        return Console.ReadLine()?.Trim() == "1";
    }

    /// <summary>Выводит нумерованный список и возвращает выбранный элемент (null — отмена или пустой список).</summary>
    public static T? Choose<T>(string title, IReadOnlyList<T> items, Func<T, string> label) where T : class
    {
        if (items.Count == 0)
        {
            Warn("Список пуст.");
            return null;
        }

        Console.WriteLine($"\n{title}");
        for (var i = 0; i < items.Count; i++)
            Console.WriteLine($"  {i + 1}. {label(items[i])}");
        Console.WriteLine("  0. Отмена");

        var index = ReadInt($"Номер (0-{items.Count}): ", 0, items.Count);
        return index == 0 ? null : items[index - 1];
    }

    public static void Ok(string message) => WriteColored(message, ConsoleColor.Green);
    public static void Warn(string message) => WriteColored(message, ConsoleColor.Yellow);
    public static void Error(string message) => WriteColored(message, ConsoleColor.Red);

    private static void WriteColored(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
