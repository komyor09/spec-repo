namespace AcademyVector.Models;

public class Course : IDescribable
{
    public static readonly string[] Categories = { "IT и разработка", "Дизайн", "Маркетинг", "Аналитика", "Менеджмент" };
    public static readonly string[] Levels = { "Начальный", "Средний", "Продвинутый" };

    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public string Level { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int Price { get; private set; }
    public int DurationHours { get; private set; }

    public int InstructorId { get; private set; }
    public Instructor Instructor { get; private set; } = null!;

    public List<CourseModule> Modules { get; private set; } = new();

    private Course()
    {
    }

    public Course(string title, string category, string level, string description,
                  Instructor instructor, int price, int durationHours)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length < 4)
            throw new DomainException("Название курса должно содержать минимум 4 символа.");

        if (!Categories.Contains(category))
            throw new DomainException("Некорректная категория курса.");

        if (!Levels.Contains(level))
            throw new DomainException("Некорректный уровень сложности.");

        if (price < 0)
            throw new DomainException("Стоимость курса не может быть отрицательной.");

        if (durationHours <= 0)
            throw new DomainException("Длительность курса должна быть больше нуля.");

        Title = title.Trim();
        Category = category;
        Level = level;
        Description = description.Trim();
        Instructor = instructor;
        Price = price;
        DurationHours = durationHours;
    }

    public bool IsFree => Price == 0;

    public CourseModule AddModule(string title)
    {
        var module = new CourseModule(title, Modules.Count + 1);
        Modules.Add(module);
        return module;
    }

    /// <summary>Все активности нужного типа по порядку модулей, например GetActivities&lt;Lesson&gt;().</summary>
    public List<T> GetActivities<T>() where T : Activity =>
        Modules.OrderBy(m => m.Order)
               .SelectMany(m => m.Activities.OrderBy(a => a.Order))
               .OfType<T>()
               .ToList();

    public string Describe() =>
        $"Курс «{Title}» [{Category}, {Level}] — {(IsFree ? "бесплатно" : $"{Price} руб.")}, {DurationHours} ч.";
}

public class CourseModule
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public int Order { get; private set; }

    public int CourseId { get; private set; }
    public Course Course { get; private set; } = null!;

    public List<Activity> Activities { get; private set; } = new();

    private CourseModule()
    {
    }

    public CourseModule(string title, int order)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Название модуля обязательно.");

        Title = title.Trim();
        Order = order;
    }

    public void AddActivity(Activity activity)
    {
        activity.SetOrder(Activities.Count + 1);
        Activities.Add(activity);
    }
}
