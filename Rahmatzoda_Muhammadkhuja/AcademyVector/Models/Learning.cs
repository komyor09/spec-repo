namespace AcademyVector.Models;

/// <summary>
/// Запись студента на курс: пройденные уроки, результаты тестов, сертификат.
/// </summary>
public class Enrollment
{
    public int Id { get; private set; }
    public DateTime EnrolledAt { get; private set; }

    public int StudentId { get; private set; }
    public Student Student { get; private set; } = null!;

    public int CourseId { get; private set; }
    public Course Course { get; private set; } = null!;

    /// <summary>Id пройденных уроков (в PostgreSQL хранится как массив integer[]).</summary>
    public List<int> CompletedLessonIds { get; private set; } = new();

    public List<QuizResult> QuizResults { get; private set; } = new();

    public string? CertificateNumber { get; private set; }

    private Enrollment()
    {
    }

    public Enrollment(Student student, Course course)
    {
        Student = student;
        Course = course;
        EnrolledAt = DateTime.Now;
    }

    public bool IsFinished => CertificateNumber != null;

    /// <summary>Прогресс в процентах. Требует загруженных Course.Modules.Activities.</summary>
    public int GetProgress()
    {
        var lessonIds = Course.GetActivities<Lesson>().Select(l => l.Id).ToList();
        if (lessonIds.Count == 0)
            return 0;

        var done = CompletedLessonIds.Count(lessonIds.Contains);
        return (int)Math.Round(100.0 * done / lessonIds.Count);
    }

    /// <summary>Отмечает урок пройденным. Возвращает false, если он уже был пройден.</summary>
    public bool CompleteLesson(Lesson lesson)
    {
        if (CompletedLessonIds.Contains(lesson.Id))
            return false;

        // Присваиваем новый список, чтобы EF Core точно увидел изменение колонки
        CompletedLessonIds = new List<int>(CompletedLessonIds) { lesson.Id };

        if (GetProgress() == 100 && CertificateNumber == null)
            CertificateNumber = $"VEC-{DateTime.Now:yyyy}-{Id:D4}";

        return true;
    }

    /// <summary>
    /// Сохраняет результат теста. Возвращает true, если тест сдан впервые (тогда начисляются баллы).
    /// </summary>
    public bool RecordQuizResult(Quiz quiz, int score)
    {
        var passed = quiz.IsPassed(score);
        var previous = QuizResults.FirstOrDefault(r => r.QuizId == quiz.Id);

        if (previous == null)
        {
            QuizResults.Add(new QuizResult(quiz, score, passed));
            return passed;
        }

        var firstPass = passed && !previous.Passed;
        previous.Update(score, passed);
        return firstPass;
    }
}

public class QuizResult
{
    public int Id { get; private set; }
    public int Score { get; private set; }
    public bool Passed { get; private set; }
    public DateTime SubmittedAt { get; private set; }

    public int EnrollmentId { get; private set; }

    public int QuizId { get; private set; }
    public Quiz Quiz { get; private set; } = null!;

    private QuizResult()
    {
    }

    public QuizResult(Quiz quiz, int score, bool passed)
    {
        Quiz = quiz;
        Score = score;
        Passed = passed;
        SubmittedAt = DateTime.Now;
    }

    /// <summary>Хранится лучший результат; однажды сданный тест остаётся сданным.</summary>
    public void Update(int score, bool passed)
    {
        Score = Math.Max(Score, score);
        Passed = Passed || passed;
        SubmittedAt = DateTime.Now;
    }
}

public enum HomeworkStatus
{
    OnReview,
    Accepted,
    NeedsWork
}

public class Homework
{
    public int Id { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public HomeworkStatus Status { get; private set; }
    public int? Score { get; private set; }
    public string TeacherComment { get; private set; } = string.Empty;
    public DateTime SubmittedAt { get; private set; }

    public int StudentId { get; private set; }
    public Student Student { get; private set; } = null!;

    public int AssignmentId { get; private set; }
    public Assignment Assignment { get; private set; } = null!;

    private Homework()
    {
    }

    public Homework(Student student, Assignment assignment, string text, string url)
    {
        Student = student;
        Assignment = assignment;
        SetSolution(text, url);
    }

    public void Resubmit(string text, string url)
    {
        SetSolution(text, url);
        Score = null;
        TeacherComment = string.Empty;
    }

    private void SetSolution(string text, string url)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("Опишите решение.");

        url = url.Trim();
        if (url.Length > 0 && !url.StartsWith("http://") && !url.StartsWith("https://"))
            throw new DomainException("Ссылка должна начинаться с http:// или https://.");

        Text = text.Trim();
        Url = url;
        Status = HomeworkStatus.OnReview;
        SubmittedAt = DateTime.Now;
    }

    /// <summary>Проверка преподавателем. Возвращает true, если работа принята впервые.</summary>
    public bool Review(bool accepted, int score, string comment)
    {
        if (score is < 0 or > 100)
            throw new DomainException("Оценка должна быть от 0 до 100.");

        if (!accepted && string.IsNullOrWhiteSpace(comment))
            throw new DomainException("При возврате на доработку нужен комментарий.");

        var firstAccept = accepted && Status != HomeworkStatus.Accepted;

        Status = accepted ? HomeworkStatus.Accepted : HomeworkStatus.NeedsWork;
        Score = score;
        TeacherComment = comment.Trim();
        return firstAccept;
    }

    public string StatusText => Status switch
    {
        HomeworkStatus.Accepted => "Принято",
        HomeworkStatus.NeedsWork => "Нужна доработка",
        _ => "На проверке"
    };
}
