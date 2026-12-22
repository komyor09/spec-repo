namespace TravelAgency.Infrastructure.Messaging;

public sealed class MessagingSettings
{
    public const string SectionName = "Messaging";

    /// <summary><c>RabbitMq</c> (по умолчанию) или <c>InMemory</c> — для локального запуска без брокера и тестов.</summary>
    public string Transport { get; init; } = "RabbitMq";

    public string Host { get; init; } = "localhost";
    public string VirtualHost { get; init; } = "/";
    public string Username { get; init; } = "guest";
    public string Password { get; init; } = "guest";

    public bool UseInMemory => string.Equals(Transport, "InMemory", StringComparison.OrdinalIgnoreCase);
}
