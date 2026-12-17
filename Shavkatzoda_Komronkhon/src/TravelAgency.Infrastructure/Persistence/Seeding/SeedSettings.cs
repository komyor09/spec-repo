namespace TravelAgency.Infrastructure.Persistence.Seeding;

public sealed class SeedSettings
{
    public const string SectionName = "Database";

    /// <summary>Применять миграции при старте приложения.</summary>
    public bool MigrateOnStartup { get; init; }

    /// <summary>Заполнять пустую базу демонстрационными турами и учётными записями.</summary>
    public bool SeedDemoData { get; init; }

    public SeedAccount? Admin { get; init; }
    public SeedAccount? Agent { get; init; }
    public SeedAccount? Customer { get; init; }
}

public sealed class SeedAccount
{
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
