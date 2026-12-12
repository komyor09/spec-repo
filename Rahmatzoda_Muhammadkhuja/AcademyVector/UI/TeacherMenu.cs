using AcademyVector.Data;
using AcademyVector.Models;
using AcademyVector.Services;
using Microsoft.EntityFrameworkCore;

namespace AcademyVector.UI;

public class TeacherMenu : Menu
{
    private readonly AcademyContext _db;
    private readonly TeacherService _service;

    public TeacherMenu(AcademyContext db)
    {
        _db = db;
        _service = new TeacherService(db);

        AddItem("Создать курс", CreateCourse);
        AddItem("Добавить урок в курс", AddLesson);
        AddItem("Проверить домашние задания", ReviewHomework);
        AddItem("Запланировать вебинар", ScheduleWebinar);
        AddItem("Удалить вебинар", DeleteWebinar);
        AddItem("Подтвердить заявки на обучение", ConfirmPayments);
        AddItem("Создать учебную группу", CreateGroup);
        AddItem("Перевести студента в группу", MoveStudent);
        AddItem("Обращения гостей", ShowInquiries);
    }

    protected override string Header => "КАБИНЕТ ПРЕПОДАВАТЕЛЯ";

    private void CreateCourse()
    {
        var title = ConsoleUi.ReadText("Название курса (от 4 символов): ");
        var category = ConsoleUi.Choose("Категория:", Course.Categories, x => x);
        if (category == null) return;
        var level = ConsoleUi.Choose("Уровень:", Course.Levels, x => x);
        if (level == null) return;
        var instructor = ConsoleUi.Choose("Преподаватель:", _db.Instructors.ToList(), i => i.FullName);
        if (instructor == null) return;
        var description = ConsoleUi.ReadText("Описание: ");
        var price = ConsoleUi.ReadInt("Цена, руб. (0 — бесплатно): ", 0, 1_000_000);
        var hours = ConsoleUi.ReadInt("Длительность, часов: ", 1, 1000);

        var course = _service.CreateCourse(title, category, level, description, instructor, price, hours);
        ConsoleUi.Ok($"Создан: {course.Describe()}");
    }

    private void AddLesson()
    {
        var course = ConsoleUi.Choose("Курс:", _db.CoursesWithContent().ToList(), c => c.Title);
        if (course == null) return;
        var module = ConsoleUi.Choose("Модуль:", course.Modules.OrderBy(m => m.Order).ToList(), m => m.Title);
        if (module == null) return;

        var title = ConsoleUi.ReadText("Название урока: ");
        var minutes = ConsoleUi.ReadInt("Длительность, минут: ", 5, 300);
        var content = ConsoleUi.ReadText("Текст урока: ");

        var lesson = _service.AddLesson(module, title, minutes, content);
        ConsoleUi.Ok($"Добавлен: {lesson.Describe()}");
    }

    private void ReviewHomework()
    {
        var homework = ConsoleUi.Choose("Работы на проверке:", _service.GetHomeworksToReview(),
            h => $"{h.Student.FullName} — {h.Assignment.Title}");
        if (homework == null) return;

        Console.WriteLine($"\nРешение: {homework.Text}");
        if (homework.Url.Length > 0)
            Console.WriteLine($"Ссылка: {homework.Url}");

        var accepted = ConsoleUi.ReadYesNo("Принять работу?");
        var score = ConsoleUi.ReadInt("Оценка (0-100): ", 0, 100);
        var comment = ConsoleUi.ReadText("Комментарий: ", allowEmpty: accepted);

        _service.ReviewHomework(homework, accepted, score, comment);
        ConsoleUi.Ok($"Готово: {homework.StatusText}, оценка {homework.Score}.");
    }

    private void ScheduleWebinar()
    {
        var title = ConsoleUi.ReadText("Название вебинара: ");
        var course = ConsoleUi.Choose("Курс:", _db.Courses.ToList(), c => c.Title);
        if (course == null) return;
        var instructor = ConsoleUi.Choose("Ведущий:", _db.Instructors.ToList(), i => i.FullName);
        if (instructor == null) return;
        var start = ConsoleUi.ReadDateTime("Начало (дд.мм.гггг чч:мм): ");
        var end = ConsoleUi.ReadDateTime("Окончание (дд.мм.гггг чч:мм): ");
        var url = ConsoleUi.ReadText("Ссылка (https://...): ");

        var webinar = _service.ScheduleWebinar(title, course, instructor, start, end, url);
        ConsoleUi.Ok($"Запланирован: {webinar.Describe()}");
    }

    private void DeleteWebinar()
    {
        var webinar = ConsoleUi.Choose("Какой вебинар удалить:", _db.Webinars.OrderBy(w => w.StartsAt).ToList(), w => w.Describe());
        if (webinar == null) return;

        _service.DeleteWebinar(webinar);
        ConsoleUi.Ok("Вебинар удалён.");
    }

    private void ConfirmPayments()
    {
        var payment = ConsoleUi.Choose("Заявки на обучение:", _service.GetPendingPayments(),
            p => $"{p.Student.FullName} → «{p.Course.Title}», {p.Amount} руб.");
        if (payment == null) return;

        _service.ConfirmPayment(payment);
        ConsoleUi.Ok($"{payment.Student.FullName} зачислен(а) на курс «{payment.Course.Title}».");
    }

    private void CreateGroup()
    {
        var name = ConsoleUi.ReadText("Название группы: ");
        var curator = ConsoleUi.Choose("Куратор:", _db.Instructors.ToList(), i => i.FullName);
        if (curator == null) return;

        var group = _service.CreateGroup(name, curator);
        ConsoleUi.Ok($"Группа «{group.Name}» создана.");
    }

    private void MoveStudent()
    {
        var student = ConsoleUi.Choose("Студент:", _db.Students.Include(s => s.Group).ToList(),
            s => $"{s.FullName} ({s.Group?.Name ?? "без группы"})");
        if (student == null) return;
        var group = ConsoleUi.Choose("Новая группа:", _db.Groups.ToList(), g => g.Name);
        if (group == null) return;

        _service.MoveStudent(student, group);
        ConsoleUi.Ok($"{student.FullName} переведён(а) в «{group.Name}».");
    }

    private void ShowInquiries()
    {
        var inquiries = _db.Inquiries.OrderByDescending(i => i.CreatedAt).ToList();
        if (inquiries.Count == 0)
        {
            Console.WriteLine("Обращений нет.");
            return;
        }

        foreach (var i in inquiries)
            Console.WriteLine($"- [{i.CreatedAt:dd.MM HH:mm}] {i.Name} ({i.Email}): {i.Message}");
    }
}
