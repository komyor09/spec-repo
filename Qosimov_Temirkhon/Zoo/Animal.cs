namespace Zoo;

/// <summary>Карточка одного обитателя зоопарка.</summary>
/// <param name="Name">Название на русском</param>
/// <param name="Latin">Латинское название</param>
/// <param name="Group">Класс животных</param>
/// <param name="Habitat">Где обитает</param>
/// <param name="Size">Размеры и вес (ориентировочно)</param>
/// <param name="Description">Краткое описание</param>
/// <param name="Art">ASCII-рисунок</param>
/// <param name="WikiTitle">Название статьи в Википедии (null, если статьи нет)</param>
public record Animal(
    string Name,
    string Latin,
    string Group,
    string Habitat,
    string Size,
    string Description,
    string Art,
    string? WikiTitle)
{
    /// <summary>Дополнительные факты (питание, срок жизни, статус и т. д.).</summary>
    public AnimalFacts? Facts { get; init; }

    /// <summary>Ссылка на статью русской Википедии.</summary>
    public string? WikiUrl => WikiTitle is null
        ? null
        : "https://ru.wikipedia.org/wiki/" + WikiTitle.Replace(' ', '_');
}
