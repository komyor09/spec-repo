using System.Text.Encodings.Web;
using System.Text.Json;

namespace LibrarySystem;

/// <summary>Сохраняет библиотеку в JSON-файл.</summary>
public sealed class JsonLibraryStorage(string path) : ILibraryStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private sealed record ItemData(string Type, int Id, string Title, int Year,
        string? Author, int Issue, int Minutes);
    private sealed record ReaderData(string Type, int Id, string FullName);
    private sealed record LoanData(int ItemId, int ReaderId, DateOnly IssuedOn, DateOnly? ReturnedOn);
    private sealed record Snapshot(List<ItemData> Items, List<ReaderData> Readers, List<LoanData> Loans);

    public void Save(Library library)
    {
        var snapshot = new Snapshot(
            library.Items.All.Select(ToData).ToList(),
            library.Readers.All
                .Select(r => new ReaderData(r is TeacherReader ? "teacher" : "student", r.Id, r.FullName))
                .ToList(),
            library.Loans
                .Select(l => new LoanData(l.Item.Id, l.Reader.Id, l.IssuedOn, l.ReturnedOn))
                .ToList());

        File.WriteAllText(path, JsonSerializer.Serialize(snapshot, Options));
    }

    public bool Load(Library library)
    {
        if (!File.Exists(path))
            return false;

        Snapshot snapshot;
        try
        {
            snapshot = JsonSerializer.Deserialize<Snapshot>(File.ReadAllText(path), Options)
                       ?? throw new LibraryException("Файл данных пуст.");
        }
        catch (JsonException ex)
        {
            throw new LibraryException($"Файл {path} повреждён: {ex.Message}");
        }

        if (snapshot.Items is null || snapshot.Readers is null || snapshot.Loans is null)
            throw new LibraryException($"Файл {path} повреждён: в нём не хватает разделов.");

        try
        {
            Fill(library, snapshot);
        }
        catch (ArgumentException ex)
        {
            throw new LibraryException($"Неверные данные в файле {path}: {ex.Message}");
        }

        return true;
    }

    private static void Fill(Library library, Snapshot snapshot)
    {
        foreach (var i in snapshot.Items)
            library.Items.Add(FromData(i));

        foreach (var r in snapshot.Readers)
            library.Readers.Add(r.Type == "teacher"
                ? new TeacherReader(r.Id, r.FullName)
                : new StudentReader(r.Id, r.FullName));

        foreach (var l in snapshot.Loans)
            library.Restore(l.ItemId, l.ReaderId, l.IssuedOn, l.ReturnedOn);
    }

    private static ItemData ToData(LibraryItem item) => item switch
    {
        AudioBook a => new("audio", a.Id, a.Title, a.Year, a.Author, 0, a.Minutes),
        Book b => new("book", b.Id, b.Title, b.Year, b.Author, 0, 0),
        Magazine m => new("magazine", m.Id, m.Title, m.Year, null, m.Issue, 0),
        _ => throw new LibraryException($"Неизвестный тип издания: {item.Kind}")
    };

    private static LibraryItem FromData(ItemData d) => d.Type switch
    {
        "audio" => new AudioBook(d.Id, d.Title, d.Year, d.Author ?? "", d.Minutes),
        "book" => new Book(d.Id, d.Title, d.Year, d.Author ?? ""),
        "magazine" => new Magazine(d.Id, d.Title, d.Year, d.Issue),
        _ => throw new LibraryException($"Неизвестный тип издания: {d.Type}")
    };
}
