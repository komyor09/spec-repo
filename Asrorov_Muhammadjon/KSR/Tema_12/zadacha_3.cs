string[] kinds = { "Книга", "Журнал", "Книга", "Книга", "Журнал" };
foreach (var group in kinds.GroupBy(k => k))
    Console.WriteLine($"{group.Key}: {group.Count()}");
