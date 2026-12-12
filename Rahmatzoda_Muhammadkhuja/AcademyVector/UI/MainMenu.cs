using AcademyVector.Data;
using AcademyVector.Models;

namespace AcademyVector.UI;

/// <summary>
/// Главное меню. Каждый кабинет работает со своим AcademyContext:
/// открыли кабинет — создали контекст, вышли — он закрылся.
/// </summary>
public class MainMenu : Menu
{
    public MainMenu()
    {
        AddItem("Кабинет гостя", OpenGuest);
        AddItem("Кабинет студента", OpenStudent);
        AddItem("Кабинет преподавателя", OpenTeacher);
        AddItem("Демонстрация полиморфизма", ShowPolymorphism);
        AddItem("Сбросить базу к демо-данным", ResetDatabase);
    }

    protected override string Header => "АКАДЕМИЯ ВЕКТОР — платформа онлайн-курсов";
    protected override string ExitLabel => "Выход";

    private static void OpenGuest()
    {
        using var db = new AcademyContext();
        new GuestMenu(db).Run();
    }

    private static void OpenStudent()
    {
        using var db = new AcademyContext();
        var student = ConsoleUi.Choose("Кто вы?", db.Students.OrderBy(s => s.FullName).ToList(),
            s => $"{s.FullName} ({s.Points} б.)");
        if (student == null) return;

        new StudentMenu(db, student).Run();
    }

    private static void OpenTeacher()
    {
        using var db = new AcademyContext();
        new TeacherMenu(db).Run();
    }

    /// <summary>
    /// Разные объекты лежат в одном списке IDescribable, а Describe() у каждого вызывается свой.
    /// </summary>
    private static void ShowPolymorphism()
    {
        using var db = new AcademyContext();

        var items = new List<IDescribable>();
        items.AddRange(db.People.ToList());       // Student и Instructor через базовый Person
        items.AddRange(db.Activities.ToList());   // Lesson, Quiz, Assignment через базовый Activity
        items.AddRange(db.Courses.ToList());
        items.AddRange(db.Webinars.ToList());

        Console.WriteLine();
        Console.WriteLine("Иерархии:");
        Console.WriteLine("  Person (abstract)   -> Student | Instructor");
        Console.WriteLine("  Activity (abstract) -> Lesson | Quiz | Assignment");
        Console.WriteLine("  IDescribable        <- Person, Activity, Course, Webinar");
        Console.WriteLine();

        foreach (var item in items)
            Console.WriteLine($"[{item.GetType().Name,-10}] {item.Describe()}");
    }

    private static void ResetDatabase()
    {
        if (!ConsoleUi.ReadYesNo("Все изменения будут потеряны. Продолжить?"))
            return;

        using var db = new AcademyContext();
        SeedData.Reset(db);
        ConsoleUi.Ok("База пересоздана.");
    }
}
