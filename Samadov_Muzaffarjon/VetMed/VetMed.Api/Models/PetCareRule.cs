namespace VetMed.Api.Models;

// ПРИНЦИП ООП: Наследование и полиморфизм правил ухода за разными видами животных
public abstract class PetCareRule
{
    public abstract string SpeciesGroup { get; }
    public abstract int CheckupIntervalDays { get; }
    public abstract decimal RecommendedFeeRub { get; }

    public abstract string BuildAdvice(Pet pet);

    public static PetCareRule ForSpecies(string species)
    {
        var text = (species ?? "").Trim().ToLower();

        if (text.Contains("собак"))
        {
            return new DogCareRule();
        }

        if (text.Contains("кош") || text.Contains("кот"))
        {
            return new CatCareRule();
        }

        return new ExoticCareRule();
    }
}

public class DogCareRule : PetCareRule
{
    public override string SpeciesGroup => "Собаки";
    public override int CheckupIntervalDays => 180;
    public override decimal RecommendedFeeRub => 1800;

    public override string BuildAdvice(Pet pet)
    {
        return $"{pet.Name}: плановый осмотр каждые {CheckupIntervalDays} дней, ежегодная вакцинация и защита от клещей.";
    }
}

public class CatCareRule : PetCareRule
{
    public override string SpeciesGroup => "Кошки";
    public override int CheckupIntervalDays => 180;
    public override decimal RecommendedFeeRub => 1600;

    public override string BuildAdvice(Pet pet)
    {
        return $"{pet.Name}: спокойный осмотр каждые {CheckupIntervalDays} дней, контроль почек и группы крови ({pet.BloodType}).";
    }
}

public class ExoticCareRule : PetCareRule
{
    public override string SpeciesGroup => "Экзотические виды, птицы и грызуны";
    public override int CheckupIntervalDays => 120;
    public override decimal RecommendedFeeRub => 2200;

    public override string BuildAdvice(Pet pet)
    {
        return $"{pet.Name}: осмотр у ратолога/орнитолога каждые {CheckupIntervalDays} дней, контроль рациона ({pet.Diet}).";
    }
}
