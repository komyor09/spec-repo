using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TravelAgency.Application.Auth;

namespace TravelAgency.IntegrationTests;

public sealed class AuthEndpointsTests(TravelAgencyApiFactory factory) : IClassFixture<TravelAgencyApiFactory>
{
    private const string Api = ApiClient.Api;

    [Fact]
    public async Task Register_IgnoresRequestedAdminRole()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync($"{Api}/auth/register", new
        {
            fullName = "Хакер",
            email = $"hacker-{Guid.NewGuid():N}@test.local",
            password = "Password123",
            role = "Admin"
        });

        var auth = await response.ReadAsync<AuthResponse>();
        auth.Role.Should().Be("Customer");
    }

    [Fact]
    public async Task Register_DuplicateEmailInAnotherCase_Returns409()
    {
        var email = $"dup-{Guid.NewGuid():N}@test.local";
        await factory.RegisterCustomerAsync(email);

        var response = await factory.CreateClient().PostAsJsonAsync(
            $"{Api}/auth/register",
            new RegisterRequest("Дубль", email.ToUpperInvariant(), "Password123"));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await response.ReadErrorCodeAsync()).Should().Be("Auth.EmailExists");
    }

    [Fact]
    public async Task Register_WithWeakPassword_Returns400()
    {
        var response = await factory.CreateClient().PostAsJsonAsync(
            $"{Api}/auth/register",
            new RegisterRequest("Иван", $"weak-{Guid.NewGuid():N}@test.local", "123"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.ReadErrorCodeAsync()).Should().Be("Auth.WeakPassword");
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns400()
    {
        var (_, auth) = await factory.RegisterCustomerAsync();

        var response = await factory.CreateClient().PostAsJsonAsync($"{Api}/auth/login", new LoginRequest(auth.Email, "Wrong12345"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Me_WithoutToken_Returns401()
    {
        var response = await factory.CreateClient().GetAsync($"{Api}/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Me_WithToken_ReturnsProfile()
    {
        var (client, auth) = await factory.RegisterCustomerAsync();

        var me = await (await client.GetAsync($"{Api}/auth/me")).ReadAsync<CurrentUserResponse>();

        me.Email.Should().Be(auth.Email);
        me.FullName.Should().Be("Турист Тестов");
        me.Role.Should().Be("Customer");
    }

    [Fact]
    public async Task Refresh_RotatesTokenAndRejectsOldOne()
    {
        var (_, auth) = await factory.RegisterCustomerAsync();
        var client = factory.CreateClient();

        var refreshed = await (await client.PostAsJsonAsync($"{Api}/auth/refresh", new RefreshTokenRequest(auth.RefreshToken)))
            .ReadAsync<AuthResponse>();
        var reuse = await client.PostAsJsonAsync($"{Api}/auth/refresh", new RefreshTokenRequest(auth.RefreshToken));

        refreshed.RefreshToken.Should().NotBe(auth.RefreshToken);
        reuse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Logout_RevokesRefreshToken()
    {
        var (client, auth) = await factory.RegisterCustomerAsync();

        (await client.PostAsync($"{Api}/auth/logout", null)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        var refresh = await factory.CreateClient().PostAsJsonAsync($"{Api}/auth/refresh", new RefreshTokenRequest(auth.RefreshToken));

        refresh.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task TamperedToken_Returns401()
    {
        var (_, auth) = await factory.RegisterCustomerAsync();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken[..^4] + "abcd");

        (await client.GetAsync($"{Api}/auth/me")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
