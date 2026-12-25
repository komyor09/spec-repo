var catalog = new Catalog();
catalog.Add("Идиот");
catalog.Add("Шахнаме");
new CatalogPrinter().Print(catalog);

class Catalog
{
    private readonly List<string> _titles = [];
    public IReadOnlyList<string> Titles => _titles;
    public void Add(string t) => _titles.Add(t);
}
class CatalogPrinter
{
    public void Print(Catalog c) =>
        Console.WriteLine($"Каталог: {string.Join(", ", c.Titles)}");
}
