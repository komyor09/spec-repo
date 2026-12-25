using System.Globalization;
using System.Text.Json;
using PostalDesk.Domain;
using PostalDesk.Services;

namespace PostalDesk;

public sealed class ConsoleMenu(ShipmentService service)
{
    private const string CancelCommand = "/назад";
    private static readonly TimeSpan KhujandOffset = TimeSpan.FromHours(5);

    public void Run()
    {
        Console.WriteLine("Почта — приём и отслеживание отправлений");
        Console.WriteLine($"Введите {CancelCommand} в любом поле, чтобы вернуться в меню.");

        while (true)
        {
            Console.WriteLine("""

                ── Главное меню ─────────────────────────
                1. Принять отправление
                2. Показать журнал
                3. Найти по трек-номеру
                4. Изменить статус
                0. Выход
                """);
            Console.Write("Ваш выбор: ");
            var choice = Console.ReadLine()?.Trim();
            if (choice is null or "0")
                return;

            try
            {
                switch (choice)
                {
                    case "1":
                        Accept();
                        break;
                    case "2":
                        ShowJournal();
                        break;
                    case "3":
                        var shipment = FindShipment();
                        if (shipment is not null)
                            ShowShipment(shipment);
                        break;
                    case "4":
                        UpdateStatus();
                        break;
                    default:
                        Console.WriteLine("Введите номер пункта из меню.");
                        break;
                }
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Действие отменено.");
            }
            catch (Exception error) when (error is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                Console.Error.WriteLine($"Ошибка: {error.Message}");
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
            {
                Console.Error.WriteLine($"Не удалось открыть или сохранить журнал: {error.Message}");
            }
        }
    }

    private void Accept()
    {
        Console.WriteLine("\n── Приём отправления ──");
        ShipmentKind kind;
        while (true)
        {
            var choice = Read("Вид (1 — письмо, 2 — посылка)");
            if (choice is "1" or "2")
            {
                kind = choice == "1" ? ShipmentKind.Letter : ShipmentKind.Parcel;
                break;
            }

            Console.WriteLine("Введите 1 или 2.");
        }

        var weight = ReadWeight();
        var sender = ReadContact("Отправитель");
        var recipient = ReadContact("Получатель");
        var number = service.Accept(kind, sender, recipient, weight);

        Console.WriteLine($"\nОтправление принято. Трек-номер: {number}");
        if (service.Find(number) is { } shipment)
            ShowShipment(shipment);
    }

    private void ShowJournal()
    {
        Console.WriteLine("\n── Журнал отправлений ──");
        var shipments = service.List();
        Console.WriteLine($"Всего отправлений: {shipments.Count}");
        foreach (var status in Enum.GetValues<ShipmentStatus>())
            Console.WriteLine($"  {status.Label()}: {shipments.Count(item => item.Status == status)}");

        if (shipments.Count == 0)
            return;

        var query = Read("Номер, получатель или город (Enter — все)");
        var filter = ReadStatusFilter();
        var result = shipments.Where(item =>
            (!filter.HasValue || item.Status == filter) &&
            (Matches(item.Number, query) || Matches(item.Recipient.Name, query) ||
             Matches(item.Recipient.City, query))).ToArray();

        Console.WriteLine($"\nНайдено: {result.Length}");
        foreach (var item in result)
        {
            Console.WriteLine($"{item.Number}  {item.Kind.Label()}  {item.Weight:0.###} кг  {item.Status.Label()}");
            Console.WriteLine($"  {item.Sender.City} → {item.Recipient.City} | {item.Recipient.Name}");
        }
    }

    private static ShipmentStatus? ReadStatusFilter()
    {
        while (true)
        {
            var input = Read("Статус (1 — принято, 2 — в пути, 3 — в отделении, 4 — выдано, Enter — все)");
            if (input.Length == 0)
                return null;
            if (int.TryParse(input, out var value) && Enum.IsDefined((ShipmentStatus)value))
                return (ShipmentStatus)value;

            Console.WriteLine("Введите номер статуса от 1 до 4 или нажмите Enter.");
        }
    }

    private Shipment? FindShipment()
    {
        var number = ReadRequired("Трек-номер", 40);
        var shipment = service.Find(number);
        if (shipment is null)
            Console.WriteLine("Отправление не найдено.");

        return shipment;
    }

    private void UpdateStatus()
    {
        Console.WriteLine("\n── Изменение статуса ──");
        var shipment = FindShipment();
        if (shipment is null)
            return;

        if (shipment.NextStatus is not { } next)
        {
            Console.WriteLine($"Отправление {shipment.Number} уже выдано.");
            return;
        }

        var confirmation = Read($"{shipment.Status.Label()} → {next.Label()}. Подтвердить? (д/н)");
        if (!confirmation.Equals("д", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Изменение отменено.");
            return;
        }

        var note = ReadBounded("Комментарий (Enter — без комментария)", 160);
        service.Advance(shipment.Number, shipment.Status, note);
        Console.WriteLine($"Статус изменён: {next.Label()}.");
    }

    private static void ShowShipment(Shipment shipment)
    {
        Console.WriteLine($"""

            ── Карточка {shipment.Number} ──
            Вид и статус: {shipment.Kind.Label()} · {shipment.Status.Label()}
            Масса: {shipment.Weight:0.###} кг | Стоимость: {shipment.Price:0.00} сомони
            Отправитель: {FormatContact(shipment.Sender)}
            Получатель: {FormatContact(shipment.Recipient)}

            История движения (время Худжанда, UTC+5):
            """);
        foreach (var entry in shipment.History.Reverse())
        {
            var note = entry.Note.Length == 0 ? "" : $" — {entry.Note}";
            var date = entry.At.ToOffset(KhujandOffset);
            Console.WriteLine($"  {date:dd.MM.yyyy HH:mm}  {entry.Status.Label()}{note}");
        }
    }

    private static string FormatContact(Contact contact) =>
        $"{contact.Name}, {contact.City}, {contact.Address}";

    private static bool Matches(string text, string query) =>
        text.Contains(query, StringComparison.OrdinalIgnoreCase);

    private static Contact ReadContact(string title)
    {
        Console.WriteLine($"\n{title}");
        return new Contact(ReadRequired("ФИО", 80), ReadRequired("Город", 60), ReadRequired("Адрес", 140));
    }

    private static decimal ReadWeight()
    {
        while (true)
        {
            var input = Read("Масса, кг (письмо до 2 кг, посылка до 20 кг)").Replace(',', '.');
            if (decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                    out var weight) && weight > 0 && decimal.Round(weight, 3) == weight)
                return weight;

            Console.WriteLine("Введите положительную массу с точностью до трёх знаков после запятой.");
        }
    }

    private static string ReadRequired(string prompt, int limit)
    {
        while (true)
        {
            var input = ReadBounded(prompt, limit);
            if (input.Length > 0)
                return input;

            Console.WriteLine("Это поле обязательно.");
        }
    }

    private static string ReadBounded(string prompt, int limit)
    {
        while (true)
        {
            var input = Read(prompt);
            if (input.Length <= limit)
                return input;

            Console.WriteLine($"Максимум {limit} символов.");
        }
    }

    private static string Read(string prompt)
    {
        Console.Write($"{prompt}: ");
        var input = Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
        if (input.Equals(CancelCommand, StringComparison.OrdinalIgnoreCase))
            throw new OperationCanceledException();

        return input;
    }
}
