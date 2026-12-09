namespace Zoo;

/// <summary>
/// Приводит любой рисунок к одному размеру и обводит рамкой.
/// </summary>
public static class ArtFrame
{
    // Размер области рисунка внутри рамки (в символах).
    // Символ консоли примерно вдвое выше своей ширины,
    // поэтому 56 x 28 на экране выглядит почти квадратом.
    public const int Width = 56;
    public const int Height = 28;

    // Полутоновая палитра: от пустого места к самому яркому
    private const string Shades = " ░▒▓█";

    /// <summary>Возвращает строки рисунка вместе с рамкой: Width + 2 на Height + 2.</summary>
    public static string[] Build(string art)
    {
        string[] inner = IsBlockArt(art) ? Scale(art) : Center(art);

        var result = new string[Height + 2];
        result[0] = "┌" + new string('─', Width) + "┐";
        for (int i = 0; i < Height; i++)
            result[i + 1] = "│" + inner[i] + "│";
        result[^1] = "└" + new string('─', Width) + "┘";
        return result;
    }

    /// <summary>Рисунок состоит только из блочных символов ░▒▓█ и пробелов?</summary>
    private static bool IsBlockArt(string art) =>
        art.All(c => Shades.Contains(c) || c == '\r' || c == '\n');

    /// <summary>
    /// Масштабирует полутоновый рисунок, сохраняя пропорции,
    /// и ставит его по центру области Width x Height.
    /// </summary>
    private static string[] Scale(string art)
    {
        double[,] src = ToBrightness(art, out int srcW, out int srcH);
        if (srcW == 0 || srcH == 0)
            return Blank();

        // Масштаб, при котором рисунок целиком влезает в область
        double scale = Math.Min((double)Width / srcW, (double)Height / srcH);
        int w = Math.Clamp((int)Math.Round(srcW * scale), 1, Width);
        int h = Math.Clamp((int)Math.Round(srcH * scale), 1, Height);
        int left = (Width - w) / 2;
        int top = (Height - h) / 2;

        // При уменьшении тонкие линии растворяются в среднем значении.
        // Поэтому подмешиваем самую контрастную точку участка:
        // на светлом фоне - самую темную, на темном - самую яркую.
        bool shrinking = scale < 1;
        bool lightBackground = Median(src) > 0.5;

        string[] rows = Blank();
        for (int y = 0; y < h; y++)
        {
            char[] line = rows[top + y].ToCharArray();
            for (int x = 0; x < w; x++)
            {
                // Средняя яркость участка исходного рисунка, который попал в эту клетку
                double value = Sample(src,
                    x * (double)srcW / w, (x + 1) * (double)srcW / w,
                    y * (double)srcH / h, (y + 1) * (double)srcH / h,
                    shrinking, lightBackground);
                int level = (int)Math.Round(value * (Shades.Length - 1));
                line[left + x] = Shades[Math.Clamp(level, 0, Shades.Length - 1)];
            }
            rows[top + y] = new string(line);
        }
        return rows;
    }

    /// <summary>
    /// Переводит символы в яркость 0..1 и обрезает пустые поля вокруг рисунка,
    /// чтобы все животные занимали рамку одинаково.
    /// </summary>
    private static double[,] ToBrightness(string art, out int width, out int height)
    {
        string[] lines = art.Replace("\r", "").Split('\n');
        int top = Array.FindIndex(lines, l => !string.IsNullOrWhiteSpace(l));
        int bottom = Array.FindLastIndex(lines, l => !string.IsNullOrWhiteSpace(l));
        if (top < 0)
        {
            width = height = 0;
            return new double[0, 0];
        }

        int first = int.MaxValue, last = -1;
        for (int i = top; i <= bottom; i++)
        {
            string l = lines[i];
            int start = l.Length - l.TrimStart(' ').Length;
            int end = l.TrimEnd(' ').Length - 1;
            if (end >= start)
            {
                first = Math.Min(first, start);
                last = Math.Max(last, end);
            }
        }

        width = last - first + 1;
        height = bottom - top + 1;
        var values = new double[height, width];
        for (int y = 0; y < height; y++)
        {
            string l = lines[top + y];
            for (int x = 0; x < width; x++)
            {
                int i = first + x;
                char c = i < l.Length ? l[i] : ' ';
                values[y, x] = (double)Shades.IndexOf(c) / (Shades.Length - 1);
            }
        }
        return values;
    }

    /// <summary>
    /// Яркость прямоугольника [x0, x1) x [y0, y1) исходного рисунка:
    /// среднее с учетом частичного покрытия клеток, при уменьшении - с подмесом контрастной точки.
    /// </summary>
    private static double Sample(double[,] src, double x0, double x1, double y0, double y1,
        bool shrinking, bool lightBackground)
    {
        double sum = 0, area = 0;
        double min = 1, max = 0;
        for (int y = (int)y0; y < Math.Ceiling(y1) && y < src.GetLength(0); y++)
        {
            double hy = Math.Min(y1, y + 1) - Math.Max(y0, y);
            for (int x = (int)x0; x < Math.Ceiling(x1) && x < src.GetLength(1); x++)
            {
                double wx = Math.Min(x1, x + 1) - Math.Max(x0, x);
                sum += src[y, x] * wx * hy;
                area += wx * hy;
                min = Math.Min(min, src[y, x]);
                max = Math.Max(max, src[y, x]);
            }
        }
        if (area <= 0)
            return 0;

        double average = sum / area;
        if (!shrinking)
            return average;
        return (average + (lightBackground ? min : max)) / 2;
    }

    /// <summary>Медианная яркость рисунка - по ней определяем, светлый ли фон.</summary>
    private static double Median(double[,] src)
    {
        double[] all = src.Cast<double>().Order().ToArray();
        return all[all.Length / 2];
    }

    /// <summary>Обычный ASCII-рисунок не масштабируем, а ставим по центру (лишнее обрезаем).</summary>
    private static string[] Center(string art)
    {
        string[] lines = art.Replace("\r", "").Split('\n');
        int artWidth = Math.Min(lines.Max(l => l.TrimEnd().Length), Width);
        int top = Math.Max(0, (Height - lines.Length) / 2);
        int left = (Width - artWidth) / 2;

        string[] rows = Blank();
        for (int i = 0; i < lines.Length && top + i < Height; i++)
        {
            string l = lines[i].TrimEnd();
            if (l.Length > Width)
                l = l[..Width];
            rows[top + i] = (new string(' ', left) + l).PadRight(Width)[..Width];
        }
        return rows;
    }

    private static string[] Blank() =>
        Enumerable.Repeat(new string(' ', Width), Height).ToArray();
}
