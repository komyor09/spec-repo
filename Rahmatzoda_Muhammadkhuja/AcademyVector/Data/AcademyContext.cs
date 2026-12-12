using AcademyVector.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademyVector.Data;

public class AcademyContext : DbContext
{
    // Поменяйте пароль/имя пользователя под свой PostgreSQL. Базу academy EF Core создаст сам.
    private const string ConnectionString =
        "Host=localhost;Port=5432;Database=academy;Username=postgres;Password=postgres";

    // Наследование Person -> Student/Instructor и Activity -> Lesson/Quiz/Assignment
    // EF Core хранит по схеме TPH: одна таблица на иерархию + колонка-дискриминатор.
    public DbSet<Person> People => Set<Person>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<StudyGroup> Groups => Set<StudyGroup>();

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseModule> Modules => Set<CourseModule>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Assignment> Assignments => Set<Assignment>();

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Homework> Homeworks => Set<Homework>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Webinar> Webinars => Set<Webinar>();
    public DbSet<Inquiry> Inquiries => Set<Inquiry>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseNpgsql(ConnectionString);

    protected override void ConfigureConventions(ModelConfigurationBuilder configuration)
    {
        // В программе используется локальное время (DateTime.Now). По умолчанию Npgsql
        // пишет DateTime в "timestamp with time zone" и требует UTC — поэтому храним без часового пояса.
        configuration.Properties<DateTime>().HaveColumnType("timestamp without time zone");
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        // У StudyGroup две связи с людьми (куратор и студенты) — уточняем, какая есть какая.
        model.Entity<StudyGroup>()
            .HasOne(g => g.Curator)
            .WithMany()
            .HasForeignKey(g => g.CuratorId);

        model.Entity<StudyGroup>()
            .HasMany(g => g.Students)
            .WithOne(s => s.Group)
            .HasForeignKey(s => s.GroupId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    /// <summary>
    /// Курсы сразу со всем содержимым: преподаватель, модули, активности и вопросы тестов.
    /// </summary>
    public IQueryable<Course> CoursesWithContent() =>
        Courses
            .Include(c => c.Instructor)
            .Include(c => c.Modules)
                .ThenInclude(m => m.Activities)
                    .ThenInclude(a => ((Quiz)a).Questions);

    /// <summary>Записи на курсы вместе с курсом (нужен для подсчёта прогресса) и результатами тестов.</summary>
    public IQueryable<Enrollment> EnrollmentsWithCourse() =>
        Enrollments
            .Include(e => e.QuizResults)
            .Include(e => e.Course)
                .ThenInclude(c => c.Modules)
                    .ThenInclude(m => m.Activities)
                        .ThenInclude(a => ((Quiz)a).Questions);
}
