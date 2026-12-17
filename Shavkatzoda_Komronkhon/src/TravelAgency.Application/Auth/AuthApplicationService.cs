using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Common;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Application.Auth;

public interface IAuthApplicationService
{
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default);
    Task<Result> LogoutAsync(Guid userId, CancellationToken ct = default);
    Task<Result<CurrentUserResponse>> GetCurrentUserAsync(Guid userId, CancellationToken ct = default);
}

public sealed class AuthApplicationService(
    IUserRepository userRepository,
    IJwtProvider jwtProvider,
    IPasswordHasher passwordHasher,
    TimeProvider timeProvider) : IAuthApplicationService
{
    public const int MinPasswordLength = 8;
    public const int MaxPasswordLength = 128;

    private static readonly Error InvalidCredentials =
        Error.Validation("Auth.InvalidCredentials", "Неверный Email или пароль.");

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || request.FullName.Trim().Length > User.FullNameMaxLength)
            return Error.Validation("Auth.InvalidFullName", $"Имя обязательно и не длиннее {User.FullNameMaxLength} символов.");

        if (!EmailAddress.IsValid(request.Email))
            return Error.Validation("Auth.InvalidEmail", "Некорректный формат Email.");

        var passwordError = ValidatePassword(request.Password);
        if (passwordError is not null)
            return passwordError;

        var email = EmailAddress.Normalize(request.Email);
        if (await userRepository.GetByEmailAsync(email, ct) is not null)
            return Error.Conflict("Auth.EmailExists", "Пользователь с таким Email уже зарегистрирован.");

        // Самостоятельная регистрация всегда создаёт клиента: роли сотрудников назначает администратор.
        var user = new User(request.FullName, email, passwordHasher.Hash(request.Password), UserRole.Customer);
        var response = IssueTokens(user);

        await userRepository.AddAsync(user, ct);
        await userRepository.SaveChangesAsync(ct);

        return response;
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
            return InvalidCredentials;

        var user = await userRepository.GetByEmailAsync(EmailAddress.Normalize(request.Email), ct);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            return InvalidCredentials;

        var response = IssueTokens(user);
        await userRepository.SaveChangesAsync(ct);
        return response;
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var invalid = Error.Validation("Auth.InvalidRefreshToken", "Refresh-токен недействителен или истёк.");
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return invalid;

        var user = await userRepository.GetByRefreshTokenHashAsync(jwtProvider.HashRefreshToken(request.RefreshToken), ct);
        if (user is null || user.RefreshTokenExpiryTimeUtc is null || user.RefreshTokenExpiryTimeUtc <= UtcNow)
            return invalid;

        // Ротация: старый refresh-токен становится недействительным сразу после использования.
        var response = IssueTokens(user);
        await userRepository.SaveChangesAsync(ct);
        return response;
    }

    public async Task<Result> LogoutAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct);
        if (user is null)
            return Result.Success();

        user.RevokeRefreshToken();
        await userRepository.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<CurrentUserResponse>> GetCurrentUserAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct);
        if (user is null)
            return Error.NotFound("User.NotFound", "Пользователь не найден.");

        return new CurrentUserResponse(user.Id, user.FullName, user.Email, user.Role.ToString(), user.CreatedAtUtc);
    }

    private AuthResponse IssueTokens(User user)
    {
        var accessToken = jwtProvider.GenerateAccessToken(user);
        var refreshToken = jwtProvider.GenerateRefreshToken();
        user.SetRefreshToken(jwtProvider.HashRefreshToken(refreshToken), UtcNow.Add(jwtProvider.RefreshTokenLifetime));

        return new AuthResponse(
            accessToken.Token,
            accessToken.ExpiresAtUtc,
            refreshToken,
            user.Id,
            user.FullName,
            user.Email,
            user.Role.ToString());
    }

    private static Error? ValidatePassword(string? password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength || password.Length > MaxPasswordLength)
            return Error.Validation("Auth.WeakPassword", $"Пароль должен содержать от {MinPasswordLength} до {MaxPasswordLength} символов.");

        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            return Error.Validation("Auth.WeakPassword", "Пароль должен содержать хотя бы одну букву и одну цифру.");

        return null;
    }

    private DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;
}
