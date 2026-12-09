namespace Zoo;

/// <summary>Каталог животных. Порядок здесь = номера в меню.</summary>
public static partial class AnimalCatalog
{
    private const string MammalGroup = "Млекопитающие";
    private const string BirdGroup = "Птицы";
    private const string ReptileGroup = "Пресмыкающиеся";
    private const string AmphibianGroup = "Земноводные";
    private const string FishGroup = "Рыбы";

    public static IReadOnlyList<Animal> All()
    {
        var animals = new List<Animal> { Muzafar() }; // Музафар всегда первый
        animals.AddRange(Cats());
        animals.AddRange(Predators());
        animals.AddRange(Hoofed());
        animals.AddRange(OtherMammals());
        animals.AddRange(Birds());
        animals.AddRange(Reptiles());
        animals.AddRange(AmphibiansAndFish());
        // Подставляем дополнительные факты и подробные описания
        return animals
            .Select(a => a with
            {
                Facts = FactsFor(a.Name),
                Description = LongDescriptionFor(a.Name) ?? a.Description, // подробное описание из Data/Descriptions.cs
            })
            .ToList();
    }
}
