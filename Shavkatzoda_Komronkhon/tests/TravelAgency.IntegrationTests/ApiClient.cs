using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TravelAgency.Application.Auth;
using TravelAgency.Domain.Entities;

namespace TravelAgency.IntegrationTests;

internal static class ApiClient
{
    public const string Api = "/api/v1";

    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task<T> ReadAsync<T>(this HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        response.IsSuccessStatusCode.Should().BeTrue($"ожидался успешный ответ, получено {(int)response.StatusCode}: {body}");
        return JsonSerializer.Deserialize<T>(body, Json)!;
    }

    public static async Task<string?> ReadErrorCodeAsync(this HttpResponseMessage response)
    {
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.TryGetProperty("code", out var code) ? code.GetString() : null;
    }

    public static async Task<HttpClient> CreateAuthenticatedClientAsync(this TravelAgencyApiFactory factory, User user)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync($"{Api}/auth/login", new LoginRequest(user.Email, TravelAgencyApiFactory.Password));
        var auth = await response.ReadAsync<AuthResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        return client;
    }

    public static async Task<(HttpClient Client, AuthResponse Auth)> RegisterCustomerAsync(this TravelAgencyApiFactory factory, string? email = null)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            $"{Api}/auth/register",
            new RegisterRequest("Турист Тестов", email ?? $"customer-{Guid.NewGuid():N}@test.local", TravelAgencyApiFactory.Password));
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await response.ReadAsync<AuthResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        return (client, auth);
    }
}
