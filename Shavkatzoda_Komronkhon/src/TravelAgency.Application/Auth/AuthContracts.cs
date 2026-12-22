namespace TravelAgency.Application.Auth;

public sealed record RegisterRequest(string FullName, string Email, string Password);

public sealed record LoginRequest(string Email, string Password);

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record AuthResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    Guid UserId,
    string FullName,
    string Email,
    string Role);

public sealed record CurrentUserResponse(Guid UserId, string FullName, string Email, string Role, DateTime CreatedAtUtc);
