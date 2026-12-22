using TravelAgency.Application.Auth;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.UnitTests.Application;

public class AuthApplicationServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IJwtProvider _jwt = Substitute.For<IJwtProvider>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly AuthApplicationService _service;

    public AuthApplicationServiceTests()
    {
        _jwt.GenerateAccessToken(Arg.Any<User>()).Returns(new AccessToken("access", TestData.Now.AddMinutes(30)));
        _jwt.GenerateRefreshToken().Returns("refresh");
        _jwt.HashRefreshToken(Arg.Any<string>()).Returns(ci => "hash:" + ci.Arg<string>());
        _jwt.RefreshTokenLifetime.Returns(TimeSpan.FromDays(7));
        _hasher.Hash(Arg.Any<string>()).Returns(ci => "pwd:" + ci.Arg<string>());
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(ci => ci.ArgAt<string>(1) == "pwd:" + ci.ArgAt<string>(0));

        _service = new AuthApplicationService(_users, _jwt, _hasher, TestData.Clock());
    }

    [Fact]
    public async Task Register_CreatesCustomerWithNormalizedEmailAndHashedRefreshToken()
    {
        var result = await _service.RegisterAsync(new RegisterRequest("Иван", " Ivan@Example.com ", "Secret123"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Role.Should().Be("Customer");
        result.Value.Email.Should().Be("ivan@example.com");
        result.Value.RefreshToken.Should().Be("refresh");
        await _users.Received(1).AddAsync(
            Arg.Is<User>(u => u.Role == UserRole.Customer && u.RefreshToken == "hash:refresh" && u.PasswordHash == "pwd:Secret123"),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("short1")]
    [InlineData("onlyletters")]
    [InlineData("12345678")]
    public async Task Register_WithWeakPassword_ReturnsError(string password)
    {
        var result = await _service.RegisterAsync(new RegisterRequest("Иван", "ivan@example.com", password));

        result.Error.Code.Should().Be("Auth.WeakPassword");
    }

    [Fact]
    public async Task Register_WithoutName_ReturnsError()
    {
        var result = await _service.RegisterAsync(new RegisterRequest(" ", "ivan@example.com", "Secret123"));

        result.Error.Code.Should().Be("Auth.InvalidFullName");
    }

    [Fact]
    public async Task Register_WithExistingEmailInDifferentCase_ReturnsConflict()
    {
        _users.GetByEmailAsync("ivan@example.com", Arg.Any<CancellationToken>())
            .Returns(new User("Иван", "ivan@example.com", "pwd", UserRole.Customer));

        var result = await _service.RegisterAsync(new RegisterRequest("Иван", "IVAN@example.com", "Secret123"));

        result.Error.Code.Should().Be("Auth.EmailExists");
    }

    [Fact]
    public async Task Login_IsCaseInsensitiveForEmail()
    {
        var user = new User("Иван", "ivan@example.com", "pwd:Secret123", UserRole.Agent);
        _users.GetByEmailAsync("ivan@example.com", Arg.Any<CancellationToken>()).Returns(user);

        var result = await _service.LoginAsync(new LoginRequest("IVAN@Example.com", "Secret123"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Role.Should().Be("Agent");
        user.RefreshToken.Should().Be("hash:refresh");
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsInvalidCredentials()
    {
        _users.GetByEmailAsync("ivan@example.com", Arg.Any<CancellationToken>())
            .Returns(new User("Иван", "ivan@example.com", "pwd:Secret123", UserRole.Customer));

        var result = await _service.LoginAsync(new LoginRequest("ivan@example.com", "wrong"));

        result.Error.Code.Should().Be("Auth.InvalidCredentials");
    }

    [Fact]
    public async Task Refresh_WithExpiredToken_ReturnsError()
    {
        var user = new User("Иван", "ivan@example.com", "pwd", UserRole.Customer);
        user.SetRefreshToken("hash:old", TestData.Now.AddMinutes(-1));
        _users.GetByRefreshTokenHashAsync("hash:old", Arg.Any<CancellationToken>()).Returns(user);

        var result = await _service.RefreshTokenAsync(new RefreshTokenRequest("old"));

        result.Error.Code.Should().Be("Auth.InvalidRefreshToken");
    }

    [Fact]
    public async Task Refresh_WithValidToken_RotatesToken()
    {
        var user = new User("Иван", "ivan@example.com", "pwd", UserRole.Customer);
        user.SetRefreshToken("hash:old", TestData.Now.AddDays(1));
        _users.GetByRefreshTokenHashAsync("hash:old", Arg.Any<CancellationToken>()).Returns(user);

        var result = await _service.RefreshTokenAsync(new RefreshTokenRequest("old"));

        result.IsSuccess.Should().BeTrue();
        user.RefreshToken.Should().Be("hash:refresh");
        user.RefreshTokenExpiryTimeUtc.Should().Be(TestData.Now.AddDays(7));
    }

    [Fact]
    public async Task Logout_RevokesRefreshToken()
    {
        var user = new User("Иван", "ivan@example.com", "pwd", UserRole.Customer);
        user.SetRefreshToken("hash:old", TestData.Now.AddDays(1));
        _users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        await _service.LogoutAsync(user.Id);

        user.RefreshToken.Should().BeNull();
        await _users.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
