using AcademyVector.Data;
using AcademyVector.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademyVector.Services;

/// <summary>Действия преподавателя: курсы, проверка ДЗ, вебинары, оплаты, группы.</summary>
public class TeacherService
{
    private readonly AcademyContext _db;

    public TeacherService(AcademyContext db)
    {
        _db = db;
    }

    public Course CreateCourse(string title, string category, string level, string description,
                               Instructor instructor, int price, int hours)
    {
        var course = new Course(title, category, level, description, instructor, price, hours);
        course.AddModule("Модуль 1. Введение");

        _db.Courses.Add(course);
        _db.SaveChanges();
        return course;
    }

    public Lesson AddLesson(CourseModule module, string title, int minutes, string content)
    {
        var lesson = new Lesson(title, minutes, content);
        module.AddActivity(lesson);
        _db.SaveChanges();
        return lesson;
    }

    public List<Homework> GetHomeworksToReview() =>
        _db.Homeworks
           .Include(h => h.Student)
           .Include(h => h.Assignment)
           .Where(h => h.Status == HomeworkStatus.OnReview)
           .ToList();

    public void ReviewHomework(Homework homework, bool accepted, int score, string comment)
    {
        if (homework.Review(accepted, score, comment))
            homework.Student.AddPoints(homework.Assignment.RewardPoints);

        _db.SaveChanges();
    }

    public Webinar ScheduleWebinar(string title, Course course, Instructor instructor,
                                   DateTime start, DateTime end, string url)
    {
        var webinar = new Webinar(title, course, instructor, start, end, url);

        var conflict = _db.Webinars
            .Where(w => w.InstructorId == instructor.Id)
            .ToList()
            .FirstOrDefault(w => w.OverlapsWith(webinar));

        if (conflict != null)
            throw new DomainException(
                $"Конфликт расписания: у {instructor.FullName} в это время уже идёт «{conflict.Title}».");

        _db.Webinars.Add(webinar);
        _db.SaveChanges();
        return webinar;
    }

    public void DeleteWebinar(Webinar webinar)
    {
        _db.Webinars.Remove(webinar);
        _db.SaveChanges();
    }

    public List<Payment> GetPendingPayments() =>
        _db.Payments
           .Include(p => p.Student)
           .Include(p => p.Course)
           .Where(p => p.Status == PaymentStatus.Pending)
           .ToList();

    /// <summary>Подтверждает заявку и зачисляет студента на курс.</summary>
    public void ConfirmPayment(Payment payment)
    {
        payment.Confirm();

        var alreadyEnrolled = _db.Enrollments.Any(e =>
            e.StudentId == payment.StudentId && e.CourseId == payment.CourseId);

        if (!alreadyEnrolled)
            _db.Enrollments.Add(new Enrollment(payment.Student, payment.Course));

        _db.SaveChanges();
    }

    public StudyGroup CreateGroup(string name, Instructor curator)
    {
        var group = new StudyGroup(name, curator);
        _db.Groups.Add(group);
        _db.SaveChanges();
        return group;
    }

    public void MoveStudent(Student student, StudyGroup group)
    {
        student.MoveToGroup(group);
        _db.SaveChanges();
    }
}
