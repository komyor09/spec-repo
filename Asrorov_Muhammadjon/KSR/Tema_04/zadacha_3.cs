string[] books = { "Идиот", "Шахнаме", "Алхимик" };
Console.WriteLine(Search.Find(books, 2));
Console.WriteLine(Search.Find(books, "Шах"));

static class Search
{
    public static string Find(string[] items, int number) =>
        $"По номеру {number}: {items[number - 1]}";

    public static string Find(string[] items, string part)
    {
        foreach (var item in items)
            if (item.Contains(part)) return $"По названию: {item}";
        return "Не найдено";
    }
}
