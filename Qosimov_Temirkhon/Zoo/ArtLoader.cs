namespace Zoo;

/// <summary>Загружает пользовательские рисунки из папки Art.</summary>
public static class ArtLoader
{
    /// <summary>
    /// Возвращает рисунок из файла Art/{номер}.txt
    /// или null, если файла нет, он пуст или не читается.
    /// </summary>
    public static string? Load(int number)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Art", $"{number}.txt");
        if (!File.Exists(path))
            return null;

        try
        {
            string art = File.ReadAllText(path).TrimEnd();
            return art.Length > 0 ? art : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null; // покажем встроенный рисунок
        }
    }
}
