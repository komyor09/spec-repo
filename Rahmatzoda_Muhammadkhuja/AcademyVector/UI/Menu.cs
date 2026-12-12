using AcademyVector.Models;

namespace AcademyVector.UI;

/// <summary>
/// Базовый класс любого меню: печатает пункты, читает выбор, запускает действие
/// и перехватывает ошибки бизнес-правил. Наследники только добавляют свои пункты.
/// </summary>
public abstract class Menu
{
    private readonly List<(string Title, Action Action)> _items = new();

    protected abstract string Header { get; }
    protected virtual string ExitLabel => "Назад";

    protected void AddItem(string title, Action action) => _items.Add((title, action));

    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {Header} ---");
            for (var i = 0; i < _items.Count; i++)
                Console.WriteLine($"{i + 1}. {_items[i].Title}");
            Console.WriteLine($"0. {ExitLabel}");
            Console.Write("Выбор: ");

            if (!int.TryParse(Console.ReadLine(), out var choice) || choice < 0 || choice > _items.Count)
            {
                ConsoleUi.Warn("Неизвестный пункт меню.");
                continue;
            }

            if (choice == 0)
                return;

            try
            {
                _items[choice - 1].Action();
            }
            catch (DomainException ex)
            {
                ConsoleUi.Error(ex.Message);
            }
            catch (Exception ex)
            {
                // Непредвиденная ошибка (например, проблема с файлом базы) — показываем и не падаем
                ConsoleUi.Error($"Ошибка: {ex.Message}");
            }
        }
    }
}
