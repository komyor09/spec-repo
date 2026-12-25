foreach (var input in new[] { "2019", "две тысячи" })
{
    bool ok = int.TryParse(input, out int year);
    Console.WriteLine(ok && year <= 2026
        ? $"Год принят: {year}"
        : $"«{input}» не является годом");
}
