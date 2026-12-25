using LibrarySystem;

Console.OutputEncoding = System.Text.Encoding.UTF8;
// чтобы русские буквы читались и с клавиатуры, и из файла
Console.InputEncoding = Console.IsInputRedirected
    ? System.Text.Encoding.UTF8
    : System.Text.Encoding.Unicode;

var today = DateOnly.FromDateTime(DateTime.Today);
var library = new Library(new CappedFinePolicy(new DailyFinePolicy(1.5m), 50m));
ILibraryStorage storage = new JsonLibraryStorage("library.json");

try
{
    if (!storage.Load(library))
        SeedData.Fill(library, today);
}
catch (LibraryException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
    return;
}

library.Changed += message => Console.WriteLine($"  * {message}");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== БИБЛИОТЕКА ===");
    Console.WriteLine("1. Каталог         5. Новый читатель");
    Console.WriteLine("2. Читатели        6. Выдать");
    Console.WriteLine("3. Поиск           7. Вернуть");
    Console.WriteLine("4. Новая книга     8. Должники");
    Console.WriteLine("9. Статистика      0. Выход");

    var choice = Ask("Выбор");
    if (choice is null or "0")
        break;

    try
    {
        Run(choice);
    }
    catch (LibraryException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Неверные данные: {ex.Message}");
    }
}

storage.Save(library);
Console.WriteLine("Данные сохранены. До свидания!");

void Run(string choice)
{
    switch (choice)
    {
        case "1":
            Print(library.Items.All);
            break;
        case "2":
            Print(library.Readers.All);
            break;
        case "3":
            var found = library.Search(Ask("Что искать") ?? "").ToList();
            if (found.Count == 0) Console.WriteLine("Ничего не найдено.");
            Print(found);
            break;
        case "4":
            var book = new Book(library.Items.NextId, Ask("Название") ?? "",
                AskNumber("Год"), Ask("Автор") ?? "");
            library.Items.Add(book);
            Console.WriteLine($"Добавлено: {book}");
            break;
        case "5":
            var id = library.Readers.NextId;
            var name = Ask("ФИО") ?? "";
            Reader reader = string.Equals(Ask("Преподаватель? (да/нет)"), "да",
                    StringComparison.OrdinalIgnoreCase)
                ? new TeacherReader(id, name)
                : new StudentReader(id, name);
            library.Readers.Add(reader);
            Console.WriteLine($"Добавлен: {reader}");
            break;
        case "6":
            library.Issue(AskNumber("Номер издания"), AskNumber("Номер читателя"), today);
            break;
        case "7":
            library.Return(AskNumber("Номер издания"), AskNumber("Номер читателя"), today);
            break;
        case "8":
            var overdue = library.Overdue(today).ToList();
            if (overdue.Count == 0) Console.WriteLine("Просрочек нет.");
            foreach (var l in overdue)
                Console.WriteLine($"{l.Reader.FullName}: «{l.Item.Title}», " +
                    $"просрочено дней: {l.OverdueDays(today)}, штраф {library.FineFor(l, today):0.00}");
            break;
        case "9":
            foreach (var (kind, total, available) in library.Statistics())
                Console.WriteLine($"{kind,-12} всего: {total}, доступно: {available}");
            break;
        default:
            Console.WriteLine("Нет такого пункта.");
            break;
    }
}

static string? Ask(string prompt)
{
    Console.Write($"{prompt}: ");
    var line = Console.ReadLine()?.Trim();
    // при вводе из файла показываем введённое
    if (Console.IsInputRedirected) Console.WriteLine(line);
    return line;
}

static int AskNumber(string prompt)
{
    while (true)
    {
        var text = Ask(prompt) ?? throw new LibraryException("Ввод прерван.");
        if (int.TryParse(text, out var number))
            return number;
        Console.WriteLine("Введите целое число.");
    }
}

static void Print<T>(IEnumerable<T> list)
{
    foreach (var item in list)
        Console.WriteLine(item);
}
