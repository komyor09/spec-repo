Book[] books =
{
    new("Шахнаме", true), new("Идиот", false), new("Алхимик", true)
};
var free = books.Where(b => b.Free).OrderBy(b => b.Title);
foreach (var b in free)
    Console.WriteLine(b.Title);

record Book(string Title, bool Free);
