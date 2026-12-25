namespace LibrarySystem;

/// <summary>Начальные данные для первого запуска.</summary>
public static class SeedData
{
    public static void Fill(Library library, DateOnly today)
    {
        library.Items.Add(new Book(1, "Чистый код", 2019, "Роберт Мартин"));
        library.Items.Add(new Book(2, "C# 12 и .NET 8", 2024, "Марк Прайс"));
        library.Items.Add(new Book(3, "Грокаем алгоритмы", 2022, "Адитья Бхаргава"));
        library.Items.Add(new Magazine(4, "Хакер", 2025, 3));
        library.Items.Add(new AudioBook(5, "Шахнаме", 2021, "Фирдоуси", 754));

        library.Readers.Add(new StudentReader(101, "Асроров Мухаммаджон"));
        library.Readers.Add(new StudentReader(102, "Алишер Каримов"));
        library.Readers.Add(new TeacherReader(201, "Мадина Рахимова"));

        library.Issue(2, 101, today.AddDays(-3));
        library.Issue(4, 102, today.AddDays(-12));
    }
}
