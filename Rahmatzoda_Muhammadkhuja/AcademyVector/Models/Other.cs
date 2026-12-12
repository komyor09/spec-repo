namespace AcademyVector.Models;

public enum PaymentStatus
{
    Pending,
    Paid
}

public class Payment
{
    public int Id { get; private set; }
    public int Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public int StudentId { get; private set; }
    public Student Student { get; private set; } = null!;

    public int CourseId { get; private set; }
    public Course Course { get; private set; } = null!;

    private Payment()
    {
    }

    public Payment(Student student, Course course, PaymentStatus status)
    {
        Student = student;
        Course = course;
        Amount = course.Price;
        Status = status;
        CreatedAt = DateTime.Now;
    }

    public void Confirm()
    {
        if (Status == PaymentStatus.Paid)
            throw new DomainException("Платёж уже подтверждён.");

        Status = PaymentStatus.Paid;
    }
}

public class Webinar : IDescribable
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public DateTime StartsAt { get; private set; }
    public DateTime EndsAt { get; private set; }
    public string Url { get; private set; } = string.Empty;

    public int CourseId { get; private set; }
    public Course Course { get; private set; } = null!;

    public int InstructorId { get; private set; }
    public Instructor Instructor { get; private set; } = null!;

    private Webinar()
    {
    }

    public Webinar(string title, Course course, Instructor instructor, DateTime startsAt, DateTime endsAt, string url)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Название вебинара обязательно.");

        if (endsAt <= startsAt)
            throw new DomainException("Время окончания должно быть позже начала.");

        if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            throw new DomainException("Ссылка должна начинаться с http:// или https://.");

        Title = title.Trim();
        Course = course;
        Instructor = instructor;
        StartsAt = startsAt;
        EndsAt = endsAt;
        Url = url.Trim();
    }

    public bool OverlapsWith(Webinar other) =>
        other.StartsAt < EndsAt && other.EndsAt > StartsAt;

    public string Describe() =>
        $"Вебинар «{Title}» {StartsAt:dd.MM.yyyy HH:mm}–{EndsAt:HH:mm} ({(int)(EndsAt - StartsAt).TotalMinutes} мин)";
}

/// <summary>Вопрос гостя консультанту.</summary>
public class Inquiry
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Inquiry()
    {
    }

    public Inquiry(string name, string email, string message)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
            throw new DomainException("Укажите имя (минимум 2 символа).");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("Укажите корректный email.");

        if (string.IsNullOrWhiteSpace(message) || message.Trim().Length < 10)
            throw new DomainException("Опишите вопрос подробнее (от 10 символов).");

        Name = name.Trim();
        Email = email.Trim();
        Message = message.Trim();
        CreatedAt = DateTime.Now;
    }
}
