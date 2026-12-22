using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;
using TravelAgency.Infrastructure.Authentication;

namespace TravelAgency.UnitTests.Infrastructure;

public class JwtProviderTests
{
    private static readonly JwtSettings Settings = new()
    {
        SecretKey = "unit-test-secret-key-that-is-long-enough-123",
        Issuer = "issuer",
        Audience = "audience",
        AccessTokenLifetimeMinutes = 15,
        RefreshTokenLifetimeDays = 3
    };

    private readonly JwtProvider _provider = new(Options.Create(Settings), TimeProvider.System);

    [Fact]
    public async Task GenerateAccessToken_ContainsUserClaimsAndIsValid()
    {
        var user = new User("Иван Петров", "ivan@example.com", "hash", UserRole.Agent);

        var token = _provider.GenerateAccessToken(user);

        var validation = await new JsonWebTokenHandler().ValidateTokenAsync(token.Token, new TokenValidationParameters
        {
            ValidIssuer = Settings.Issuer,
            ValidAudience = Settings.Audience,
            IssuerSigningKey = JwtProvider.CreateSigningKey(Settings.SecretKey)
        });

        validation.IsValid.Should().BeTrue();
        validation.Claims["sub"].Should().Be(user.Id.ToString());
        validation.Claims["email"].Should().Be("ivan@example.com");
        validation.Claims["role"].Should().Be("Agent");
        token.ExpiresAtUtc.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(15), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task GenerateAccessToken_SignedWithAnotherKey_IsRejected()
    {
        var token = _provider.GenerateAccessToken(new User("Иван", "ivan@example.com", "hash", UserRole.Customer));

        var validation = await new JsonWebTokenHandler().ValidateTokenAsync(token.Token, new TokenValidationParameters
        {
            ValidIssuer = Settings.Issuer,
            ValidAudience = Settings.Audience,
            IssuerSigningKey = JwtProvider.CreateSigningKey("another-secret-key-that-is-long-enough-456")
        });

        validation.IsValid.Should().BeFalse();
    }

    [Fact]
    public void GenerateRefreshToken_ReturnsUniqueValues()
    {
        _provider.GenerateRefreshToken().Should().NotBe(_provider.GenerateRefreshToken());
    }

    [Fact]
    public void HashRefreshToken_IsDeterministicSha256Hex()
    {
        var hash = _provider.HashRefreshToken("token");

        hash.Should().HaveLength(64).And.Be(_provider.HashRefreshToken("token"));
        hash.Should().NotBe(_provider.HashRefreshToken("token2"));
    }

    [Fact]
    public void RefreshTokenLifetime_ComesFromSettings() =>
        _provider.RefreshTokenLifetime.Should().Be(TimeSpan.FromDays(3));
}

public class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Hash_ThenVerify_Succeeds()
    {
        var hash = _hasher.Hash("Secret123");

        _hasher.Verify("Secret123", hash).Should().BeTrue();
        _hasher.Verify("secret123", hash).Should().BeFalse();
    }

    [Fact]
    public void Hash_UsesRandomSalt() =>
        _hasher.Hash("Secret123").Should().NotBe(_hasher.Hash("Secret123"));

    [Theory]
    [InlineData("")]
    [InlineData("no-dot")]
    [InlineData("not base64.!!!")]
    public void Verify_WithMalformedHash_ReturnsFalse(string hash) =>
        _hasher.Verify("Secret123", hash).Should().BeFalse();
}
