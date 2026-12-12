using AcademyVector.Data;
using AcademyVector.Models;
using AcademyVector.Services;
using Microsoft.EntityFrameworkCore;

namespace AcademyVector.UI;

public class StudentMenu : Menu
{
    private readonly AcademyContext _db;
    private readonly StudentService _service;
    private readonly Student _student;

    public StudentMenu(AcademyContext db, Student student)
    {
        _db = db;
        _service = new StudentService(db);
        _student = student;

        AddItem("Мои курсы и прогресс", ShowMyCourses);
        AddItem("Записаться на курс", EnrollToCourse);
        AddItem("Пройти урок", TakeLesson);
        AddItem("Пройти тест", TakeQuiz);
        AddItem("Сдать домашнее задание", SubmitHomework);
        AddItem("Мои домашние задания", ShowMyHomeworks);
        AddItem("Расписание вебинаров", ShowWebinars);
    }

    protected override string Header => $"КАБИНЕТ СТУДЕНТА: {_student.FullName} | Баллы: {_student.Points}";

    private void ShowMyCourses()
    {
        var enrollments = _service.GetEnrollments(_student);
        if (enrollments.Count == 0)
        {
            Console.WriteLine("Вы пока не записаны ни на один курс.");
            return;
        }

        foreach (var e in enrollments)
        {
            var certificate = e.CertificateNumber ?? "ещё нет";
            Console.WriteLine($"- {e.Course.Title}: {e.GetProgress()}% | сертификат: {certificate}");
        }
    }

    private void EnrollToCourse()
    {
        var course = ConsoleUi.Choose("Выберите курс:", _db.Courses.ToList(), c => c.Describe());
        if (course == null) return;

        var payNow = course.IsFree || ConsoleUi.ReadYesNo("Оплатить сразу? (иначе — заявка на подтверждение)");
        ConsoleUi.Ok(_service.Enroll(_student, course, payNow));
    }

    private void TakeLesson()
    {
        var enrollment = ChooseMyCourse();
        if (enrollment == null) return;

        var lesson = ConsoleUi.Choose("Выберите урок:", enrollment.Course.GetActivities<Lesson>(), l =>
            (enrollment.CompletedLessonIds.Contains(l.Id) ? "[✓] " : "[ ] ") + l.Describe());
        if (lesson == null) return;

        Console.WriteLine($"\n=== {lesson.Title} ===\n{lesson.Content}\n");
        _service.CompleteLesson(_student, enrollment, lesson);
        ConsoleUi.Ok($"Урок пройден. Прогресс по курсу: {enrollment.GetProgress()}%");

        if (enrollment.IsFinished)
            ConsoleUi.Ok($"Курс завершён! Номер сертификата: {enrollment.CertificateNumber}");
    }

    private void TakeQuiz()
    {
        var enrollment = ChooseMyCourse();
        if (enrollment == null) return;

        var quiz = ConsoleUi.Choose("Выберите тест:", enrollment.Course.GetActivities<Quiz>(), q => q.Describe());
        if (quiz == null) return;

        var answers = new List<int>();
        foreach (var question in quiz.Questions)
        {
            Console.WriteLine($"\n{question.Text}");
            for (var i = 0; i < question.Options.Count; i++)
                Console.WriteLine($"  {i + 1}. {question.Options[i]}");

            answers.Add(ConsoleUi.ReadInt("Ваш ответ: ", 1, question.Options.Count) - 1);
        }

        var score = _service.SubmitQuiz(_student, enrollment, quiz, answers);
        if (quiz.IsPassed(score))
            ConsoleUi.Ok($"Тест сдан: {score}%");
        else
            ConsoleUi.Warn($"Тест не сдан: {score}% (нужно {quiz.PassingScore}%)");

        for (var i = 0; i < quiz.Questions.Count; i++)
        {
            var q = quiz.Questions[i];
            Console.WriteLine($"  {(q.IsCorrect(answers[i]) ? "Верно" : "Ошибка")}: {q.Explanation}");
        }
    }

    private void SubmitHomework()
    {
        var enrollment = ChooseMyCourse();
        if (enrollment == null) return;

        var assignment = ConsoleUi.Choose("Выберите задание:", enrollment.Course.GetActivities<Assignment>(), a => a.Describe());
        if (assignment == null) return;

        Console.WriteLine(assignment.Description);
        var text = ConsoleUi.ReadText("Описание решения: ");
        var url = ConsoleUi.ReadText("Ссылка на решение (Enter — без ссылки): ", allowEmpty: true);

        var homework = _service.SubmitHomework(_student, assignment, text, url);
        ConsoleUi.Ok($"Решение отправлено, статус: {homework.StatusText}");
    }

    private void ShowMyHomeworks()
    {
        var homeworks = _service.GetHomeworks(_student);
        if (homeworks.Count == 0)
        {
            Console.WriteLine("Домашних заданий пока нет.");
            return;
        }

        foreach (var h in homeworks)
        {
            var score = h.Score?.ToString() ?? "-";
            Console.WriteLine($"- {h.Assignment.Title}: {h.StatusText}, оценка {score}. {h.TeacherComment}");
        }
    }

    private void ShowWebinars()
    {
        var webinars = _db.Webinars
            .Include(w => w.Course)
            .OrderBy(w => w.StartsAt)
            .ToList();

        foreach (var w in webinars)
            Console.WriteLine($"- {w.Describe()} | {w.Course.Title} | {w.Url}");
    }

    private Enrollment? ChooseMyCourse() =>
        ConsoleUi.Choose("Выберите ваш курс:", _service.GetEnrollments(_student), e => e.Course.Title);
}
