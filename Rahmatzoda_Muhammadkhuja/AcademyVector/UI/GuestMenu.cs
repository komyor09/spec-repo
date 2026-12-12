using AcademyVector.Data;
using AcademyVector.Models;

namespace AcademyVector.UI;

public class GuestMenu : Menu
{
    private readonly AcademyContext _db;

    public GuestMenu(AcademyContext db)
    {
        _db = db;

        AddItem("Каталог курсов", ShowCatalog);
        AddItem("Преподаватели", ShowInstructors);
        AddItem("Задать вопрос консультанту", AskQuestion);
    }

    protected override string Header => "КАБИНЕТ ГОСТЯ";

    private void ShowCatalog()
    {
        foreach (var course in _db.CoursesWithContent().ToList())
        {
            Console.WriteLine($"\n{course.Describe()}");
            Console.WriteLine($"  Преподаватель: {course.Instructor.FullName}");
            Console.WriteLine($"  {course.Description}");

            foreach (var module in course.Modules.OrderBy(m => m.Order))
            {
                Console.WriteLine($"  {module.Title}");
                foreach (var activity in module.Activities.OrderBy(a => a.Order))
                    Console.WriteLine($"    - {activity.Describe()}");
            }
        }
    }

    private void ShowInstructors()
    {
        foreach (var instructor in _db.Instructors.ToList())
            Console.WriteLine($"- {instructor.Describe()}");
    }

    private void AskQuestion()
    {
        var name = ConsoleUi.ReadText("Ваше имя: ");
        var email = ConsoleUi.ReadText("Email: ");
        var message = ConsoleUi.ReadText("Вопрос (от 10 символов): ");

        _db.Inquiries.Add(new Inquiry(name, email, message));
        _db.SaveChanges();
        ConsoleUi.Ok("Спасибо! Консультант ответит вам на почту.");
    }
}
