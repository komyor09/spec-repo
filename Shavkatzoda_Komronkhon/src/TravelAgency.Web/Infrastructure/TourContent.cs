namespace TravelAgency.Web.Infrastructure;

/// <summary>
/// Структурированное описание тура. Описание хранится в API обычным текстом, а разделы
/// размечаются строками «## Заголовок» и пунктами «- …»:
/// <code>
/// Вводный текст о туре.
///
/// ## Главное
/// - Ключевое впечатление
/// ## Программа
/// - День 1 | Прилёт | Трансфер в отель, ужин
/// ## Включено
/// - Перелёт
/// ## Не включено
/// - Виза
/// ## Галерея
/// - https://…/photo.jpg | Подпись | Автор, лицензия
/// </code>
/// Текст без разметки целиком считается вводным — старые описания отображаются как раньше.
/// </summary>
public sealed record TourContent(
    IReadOnlyList<string> Intro,
    IReadOnlyList<string> Highlights,
    IReadOnlyList<TourDay> Program,
    IReadOnlyList<string> Included,
    IReadOnlyList<string> Excluded,
    IReadOnlyList<TourPhoto> Gallery,
    IReadOnlyList<TourSection> Other)
{
    public static readonly TourContent Empty = new([], [], [], [], [], [], []);

    /// <summary>Первый абзац вводного текста — для карточек и мета-описания.</summary>
    public string Summary => Intro.Count > 0 ? Intro[0] : string.Empty;

    public static TourContent Parse(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return Empty;

        var intro = new List<string>();
        var highlights = new List<string>();
        var program = new List<TourDay>();
        var included = new List<string>();
        var excluded = new List<string>();
        var gallery = new List<TourPhoto>();
        var other = new List<TourSection>();

        string? section = null;
        List<string>? otherLines = null;
        var paragraph = new List<string>();

        void FlushParagraph()
        {
            if (paragraph.Count == 0) return;
            var text = string.Join(' ', paragraph);
            if (section is null) intro.Add(text);
            else otherLines?.Add(text);
            paragraph.Clear();
        }

        foreach (var raw in description.Replace("\r\n", "\n").Split('\n'))
        {
            var line = raw.Trim();
            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                FlushParagraph();
                section = line[3..].Trim();
                otherLines = null;
                if (Kind(section) == SectionKind.Other)
                {
                    otherLines = [];
                    other.Add(new TourSection(section, otherLines));
                }
                continue;
            }

            if (line.Length == 0)
            {
                FlushParagraph();
                continue;
            }

            var isItem = line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("• ", StringComparison.Ordinal);
            if (!isItem || section is null)
            {
                paragraph.Add(isItem ? line[2..].Trim() : line);
                continue;
            }

            FlushParagraph();
            var item = line[2..].Trim();
            switch (Kind(section))
            {
                case SectionKind.Highlights: highlights.Add(item); break;
                case SectionKind.Included: included.Add(item); break;
                case SectionKind.Excluded: excluded.Add(item); break;
                case SectionKind.Program:
                    program.Add(ParseDay(item, program.Count + 1));
                    break;
                case SectionKind.Gallery:
                    if (ParsePhoto(item) is { } photo) gallery.Add(photo);
                    break;
                default: otherLines!.Add(item); break;
            }
        }

        FlushParagraph();
        return new TourContent(intro, highlights, program, included, excluded, gallery, other);
    }

    private static TourDay ParseDay(string item, int number)
    {
        var parts = item.Split('|', 3, StringSplitOptions.TrimEntries);
        return parts.Length switch
        {
            3 => new TourDay(parts[0], parts[1], parts[2]),
            2 => new TourDay($"День {number}", parts[0], parts[1]),
            _ => new TourDay($"День {number}", item, string.Empty)
        };
    }

    private static TourPhoto? ParsePhoto(string item)
    {
        var parts = item.Split('|', 3, StringSplitOptions.TrimEntries);
        if (!Uri.TryCreate(parts[0], UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            return null;

        return new TourPhoto(
            uri.ToString(),
            parts.Length > 1 ? parts[1] : string.Empty,
            parts.Length > 2 ? parts[2] : string.Empty);
    }

    private enum SectionKind { Highlights, Program, Included, Excluded, Gallery, Other }

    private static SectionKind Kind(string title) => title.ToLowerInvariant() switch
    {
        "главное" or "особенности" or "впечатления" => SectionKind.Highlights,
        "программа" or "программа по дням" or "маршрут" => SectionKind.Program,
        "включено" or "в стоимость входит" => SectionKind.Included,
        "не включено" or "оплачивается отдельно" => SectionKind.Excluded,
        "галерея" or "фото" or "фотографии" => SectionKind.Gallery,
        _ => SectionKind.Other
    };
}

public sealed record TourDay(string Label, string Title, string Text);

public sealed record TourPhoto(string Url, string Caption, string Credit);

public sealed record TourSection(string Title, IReadOnlyList<string> Lines);
