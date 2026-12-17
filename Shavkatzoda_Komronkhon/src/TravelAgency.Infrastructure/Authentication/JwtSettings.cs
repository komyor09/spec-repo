using System.ComponentModel.DataAnnotations;

namespace TravelAgency.Infrastructure.Authentication;

public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";

    /// <summary>Секрет HMAC-SHA256. Не менее 32 символов; в продакшене задаётся через переменную окружения JwtSettings__SecretKey.</summary>
    [Required, MinLength(32)]
    public string SecretKey { get; init; } = string.Empty;

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    [Range(1, 1440)]
    public int AccessTokenLifetimeMinutes { get; init; } = 30;

    [Range(1, 90)]
    public int RefreshTokenLifetimeDays { get; init; } = 7;
}
