using TravelAgency.Domain.Common;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Domain.Entities;

public sealed class User : BaseEntity
{
    public const int FullNameMaxLength = 150;

    private User() { }

    public User(string fullName, string email, string passwordHash, UserRole role)
    {
        FullName = fullName.Trim();
        Email = EmailAddress.Normalize(email);
        PasswordHash = passwordHash;
        Role = role;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }

    /// <summary>SHA-256 хеш refresh-токена (сам токен в БД не хранится).</summary>
    public string? RefreshToken { get; private set; }
    public DateTime? RefreshTokenExpiryTimeUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public void SetRefreshToken(string refreshTokenHash, DateTime expiryTimeUtc)
    {
        RefreshToken = refreshTokenHash;
        RefreshTokenExpiryTimeUtc = expiryTimeUtc;
    }

    public void RevokeRefreshToken()
    {
        RefreshToken = null;
        RefreshTokenExpiryTimeUtc = null;
    }

    public void ChangeRole(UserRole role) => Role = role;
}
