namespace TravelAgency.Api.Extensions;

public static class AuthorizationPolicies
{
    /// <summary>Сотрудники агентства: агенты и администраторы.</summary>
    public const string Staff = nameof(Staff);

    public const string Admin = nameof(Admin);

    /// <summary>Политика ограничения частоты запросов к эндпоинтам аутентификации.</summary>
    public const string AuthRateLimit = "auth";
}
