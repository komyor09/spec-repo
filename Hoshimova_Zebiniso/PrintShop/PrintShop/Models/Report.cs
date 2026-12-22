namespace PrintShop.Models;

/// <summary>Одна строка отчёта: вид продукции, сколько штук напечатано и на какую сумму.</summary>
public class ReportRow
{
    public string Kind { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Revenue { get; set; }
}

/// <summary>
/// ОТЧЁТЫ И ПОИСК с помощью LINQ.
/// LINQ — запросы к спискам: Where (фильтр), Select (преобразование),
/// GroupBy (группировка), Sum (сумма), OrderByDescending (сортировка).
/// </summary>
public static class Report
{
    /// <summary>Заказы без отменённых — только они приносят деньги.</summary>
    private static IEnumerable<Order> Active(List<Order> orders)
    {
        return orders.Where(o => o.Status != OrderStatus.Cancelled);
    }

    /// <summary>Общая сумма всех заказов.</summary>
    public static decimal TotalRevenue(List<Order> orders)
    {
        return Active(orders).Sum(o => o.GetPrice());
    }

    /// <summary>Сколько клиенты ещё должны.</summary>
    public static decimal TotalDebt(List<Order> orders)
    {
        return Active(orders).Sum(o => o.Debt);
    }

    /// <summary>Выручка по видам продукции: визитки, листовки, баннеры.</summary>
    public static List<ReportRow> RevenueByKind(List<Order> orders)
    {
        return Active(orders)
            .SelectMany(o => o.Items)            // все позиции всех заказов в один список
            .GroupBy(item => item.KindName)      // группируем по виду изделия
            .Select(group => new ReportRow
            {
                Kind = group.Key,
                Quantity = group.Sum(item => item.Quantity),
                Revenue = group.Sum(item => item.GetPrice())
            })
            .OrderByDescending(row => row.Revenue)
            .ToList();
    }

    /// <summary>Поиск заказов по имени клиента (без учёта регистра букв).</summary>
    public static List<Order> Search(List<Order> orders, string text)
    {
        return orders
            .Where(o => o.CustomerName.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
