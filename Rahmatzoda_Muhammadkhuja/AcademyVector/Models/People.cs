namespace AcademyVector.Models;

/// <summary>
/// Абстрактный пользователь платформы. Создать "просто Person" нельзя — только студента или преподавателя.
/// В базе все люди хранятся в одной таблице People (наследование TPH в EF Core).
/// </summary>
public abstract class Person : IDescribable
{
    public int Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;

    protected Person()
    {
        // нужен EF Core для загрузки из базы
    }

    protected Person(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Имя пользователя обязательно.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("Укажите корректный email.");

        FullName = fullName.Trim();
        Email = email.Trim();
    }

    /// <summary>Название роли — у каждого наследника своё.</summary>
    public abstract string Role { get; }

    public abstract string Describe();
}

public class Student : Person
{
    public int Points { get; private set; }

    public int? GroupId { get; private set; }
    public StudyGroup? Group { get; private set; }

    private Student()
    {
    }

    public Student(string fullName, string email, StudyGroup? group = null, int points = 0)
        : base(fullName, email)
    {
        Group = group;
        Points = Math.Max(0, points);
    }

    public override string Role => "Студент";

    public void AddPoints(int points)
    {
        if (points < 0)
            throw new DomainException("Нельзя начислить отрицательное количество баллов.");

        Points += points;
    }

    public void MoveToGroup(StudyGroup? group)
    {
        Group = group;
        GroupId = group?.Id;
    }

    public override string Describe() => $"Студент {FullName} — {Points} баллов";
}

public class Instructor : Person
{
    public string Title { get; private set; } = string.Empty;
    public string Specialization { get; private set; } = string.Empty;
    public int ExperienceYears { get; private set; }

    private Instructor()
    {
    }

    public Instructor(string fullName, string email, string title, string specialization, int experienceYears)
        : base(fullName, email)
    {
        Title = title.Trim();
        Specialization = specialization.Trim();
        ExperienceYears = Math.Max(0, experienceYears);
    }

    public override string Role => "Преподаватель";

    public override string Describe() =>
        $"Преподаватель {FullName} — {Title}, опыт {ExperienceYears} лет ({Specialization})";
}

public class StudyGroup
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public int CuratorId { get; private set; }
    public Instructor Curator { get; private set; } = null!;

    public List<Student> Students { get; private set; } = new();

    private StudyGroup()
    {
    }

    public StudyGroup(string name, Instructor curator)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Название группы не может быть пустым.");

        Name = name.Trim();
        Curator = curator;
    }
}
