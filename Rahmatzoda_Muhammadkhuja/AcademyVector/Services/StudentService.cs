using AcademyVector.Data;
using AcademyVector.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademyVector.Services;

/// <summary>Действия студента: запись на курс, уроки, тесты, домашние задания.</summary>
public class StudentService
{
    private readonly AcademyContext _db;

    public StudentService(AcademyContext db)
    {
        _db = db;
    }

    public List<Enrollment> GetEnrollments(Student student) =>
        _db.EnrollmentsWithCourse()
           .Where(e => e.StudentId == student.Id)
           .ToList();

    /// <summary>
    /// Записывает студента на курс. Бесплатный курс или оплата сразу — зачисление сразу.
    /// Иначе создаётся заявка, которую подтверждает преподаватель.
    /// </summary>
    public string Enroll(Student student, Course course, bool payNow)
    {
        if (_db.Enrollments.Any(e => e.StudentId == student.Id && e.CourseId == course.Id))
            throw new DomainException("Вы уже записаны на этот курс.");

        if (!course.IsFree && !payNow)
        {
            var hasPending = _db.Payments.Any(p =>
                p.StudentId == student.Id && p.CourseId == course.Id && p.Status == PaymentStatus.Pending);

            if (hasPending)
                throw new DomainException("Заявка на этот курс уже отправлена и ждёт подтверждения.");

            _db.Payments.Add(new Payment(student, course, PaymentStatus.Pending));
            _db.SaveChanges();
            return "Заявка отправлена преподавателю на подтверждение.";
        }

        _db.Payments.Add(new Payment(student, course, PaymentStatus.Paid));
        _db.Enrollments.Add(new Enrollment(student, course));
        _db.SaveChanges();
        return $"Вы зачислены на курс «{course.Title}».";
    }

    public void CompleteLesson(Student student, Enrollment enrollment, Lesson lesson)
    {
        if (enrollment.CompleteLesson(lesson))
            student.AddPoints(lesson.RewardPoints);

        _db.SaveChanges();
    }

    /// <summary>Проверяет ответы, сохраняет результат, начисляет баллы при первой сдаче. Возвращает процент.</summary>
    public int SubmitQuiz(Student student, Enrollment enrollment, Quiz quiz, List<int> answers)
    {
        var score = quiz.CalculateScore(answers);

        if (enrollment.RecordQuizResult(quiz, score))
            student.AddPoints(quiz.RewardPoints);

        _db.SaveChanges();
        return score;
    }

    public Homework SubmitHomework(Student student, Assignment assignment, string text, string url)
    {
        var existing = _db.Homeworks.FirstOrDefault(h =>
            h.StudentId == student.Id && h.AssignmentId == assignment.Id);

        if (existing != null)
        {
            existing.Resubmit(text, url);
            _db.SaveChanges();
            return existing;
        }

        var homework = new Homework(student, assignment, text, url);
        _db.Homeworks.Add(homework);
        _db.SaveChanges();
        return homework;
    }

    public List<Homework> GetHomeworks(Student student) =>
        _db.Homeworks
           .Include(h => h.Assignment)
           .Where(h => h.StudentId == student.Id)
           .ToList();
}
