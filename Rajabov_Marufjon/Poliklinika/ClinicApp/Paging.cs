namespace ClinicApp;

// Одна страница списка (тема 5.3: record с вычисляемыми свойствами).
// Items — элементы этой страницы, TotalCount — сколько всего элементов во всём списке.
public sealed record Page<T>(IReadOnlyList<T> Items, int TotalCount, int PageNumber, int PageSize)
{
    // Сколько всего страниц получится.
    public int TotalPages => TotalCount == 0 ? 1 : (TotalCount + PageSize - 1) / PageSize;

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;
}

// Разбиение списка на страницы.
public static class Paging
{
    // Обобщённый метод (тема 11.3): работает с любым списком — T подставляет компилятор.
    public static Page<T> Paginate<T>(this IEnumerable<T> source, int pageNumber, int pageSize)
    {
        List<T> all = source.ToList();
        (int page, int size) = Normalize(pageNumber, pageSize);

        List<T> items = all
            .Skip((page - 1) * size)
            .Take(size)
            .ToList();

        return new Page<T>(items, all.Count, page, size);
    }

    // Ограничивает номер страницы и размер страницы допустимыми значениями.
    // Возвращает сразу два числа — кортеж (тема 4.3).
    public static (int Page, int Size) Normalize(int pageNumber, int pageSize)
    {
        int size = Math.Clamp(pageSize, 1, 50);
        int page = Math.Max(pageNumber, 1);
        return (page, size);
    }
}
