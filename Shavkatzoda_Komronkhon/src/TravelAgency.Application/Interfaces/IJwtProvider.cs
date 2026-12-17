using TravelAgency.Domain.Entities;

namespace TravelAgency.Application.Interfaces;

public sealed record AccessToken(string Token, DateTime ExpiresAtUtc);

public interface IJwtProvider
{
    AccessToken GenerateAccessToken(User user);
    string GenerateRefreshToken();
    string HashRefreshToken(string refreshToken);
    TimeSpan RefreshTokenLifetime { get; }
}
