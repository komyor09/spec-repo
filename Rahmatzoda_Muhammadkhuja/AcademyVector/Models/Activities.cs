namespace AcademyVector.Models;

/// <summary>
/// Абстрактная учебная активность внутри модуля курса: урок, тест или домашнее задание.
/// Все наследники лежат в одной таблице Activities (TPH).
/// </summary>
public abstract class Activity : IDescribable
{
    public int Id { get; private set; }
    public string Title { get; protected set; } = string.Empty;
    public int Order { get; private set; }

    public int ModuleId { get; private set; }
    public CourseModule Module { get; private set; } = null!;

    protected Activity()
    {
    }

    protected Activity(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Название учебной активности обязательно.");

        Title = title.Trim();
    }

    internal void SetOrder(int order) => Order = order;

    /// <summary>Вид активности ("Урок", "Тест", ...).</summary>
    public abstract string Kind { get; }

    /// <summary>Сколько баллов получает студент за выполнение.</summary>
    public abstract int RewardPoints { get; }

    public virtual string Describe() => $"{Kind} «{Title}» (+{RewardPoints} б.)";
}

public class Lesson : Activity
{
    public int DurationMinutes { get; private set; }
    public string Content { get; private set; } = string.Empty;

    private Lesson()
    {
    }

    public Lesson(string title, int durationMinutes, string content) : base(title)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Текст урока обязателен.");

        DurationMinutes = Math.Max(5, durationMinutes);
        Content = content.Trim();
    }

    public override string Kind => "Урок";
    public override int RewardPoints => 25;

    public override string Describe() => $"Урок «{Title}» ({DurationMinutes} мин)";
}

public class Quiz : Activity
{
    public int PassingScore { get; private set; }
    public int Reward { get; private set; }
    public List<QuizQuestion> Questions { get; private set; } = new();

    private Quiz()
    {
    }

    public Quiz(string title, int passingScore, int reward, List<QuizQuestion> questions) : base(title)
    {
        if (questions.Count == 0)
            throw new DomainException("В тесте должен быть хотя бы один вопрос.");

        PassingScore = Math.Clamp(passingScore, 10, 100);
        Reward = Math.Max(10, reward);
        Questions = questions;
    }

    public override string Kind => "Тест";
    public override int RewardPoints => Reward;

    /// <summary>Процент правильных ответов (0–100).</summary>
    public int CalculateScore(IReadOnlyList<int> answers)
    {
        var correct = 0;
        for (var i = 0; i < Questions.Count; i++)
        {
            if (i < answers.Count && Questions[i].IsCorrect(answers[i]))
                correct++;
        }

        return (int)Math.Round(100.0 * correct / Questions.Count);
    }

    public bool IsPassed(int score) => score >= PassingScore;

    public override string Describe() => $"Тест «{Title}», порог {PassingScore}%, награда +{Reward} б.";
}

public class QuizQuestion
{
    public int Id { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public List<string> Options { get; private set; } = new();
    public int CorrectIndex { get; private set; }
    public string Explanation { get; private set; } = string.Empty;

    public int QuizId { get; private set; }

    private QuizQuestion()
    {
    }

    public QuizQuestion(string text, List<string> options, int correctIndex, string explanation = "")
    {
        if (string.IsNullOrWhiteSpace(text) || options.Count < 2)
            throw new DomainException("Вопрос должен иметь текст и минимум 2 варианта ответа.");

        if (correctIndex < 0 || correctIndex >= options.Count)
            throw new DomainException("Индекс правильного ответа вне диапазона вариантов.");

        Text = text.Trim();
        Options = options;
        CorrectIndex = correctIndex;
        Explanation = explanation.Trim();
    }

    public bool IsCorrect(int answerIndex) => answerIndex == CorrectIndex;
}

public class Assignment : Activity
{
    public string Description { get; private set; } = string.Empty;

    private Assignment()
    {
    }

    public Assignment(string title, string description) : base(title)
    {
        Description = description.Trim();
    }

    public override string Kind => "Домашнее задание";
    public override int RewardPoints => 50;
}
