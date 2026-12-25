var shelf = new Dictionary<int, string>
{
    [1] = "Чистый код",
    [2] = "Шахнаме"
};
foreach (int id in new[] { 2, 7 })
{
    if (shelf.TryGetValue(id, out var title))
        Console.WriteLine($"№{id}: {title}");
    else
        Console.WriteLine($"№{id}: такой книги нет");
}
