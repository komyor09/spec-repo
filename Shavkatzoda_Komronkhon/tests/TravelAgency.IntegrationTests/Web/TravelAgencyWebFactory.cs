extern alias web;

using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using WebProgram = web::Program;
using TravelAgencyApiClient = web::TravelAgency.Web.Services.TravelAgencyApiClient;
using TokenRefreshCookieEvents = web::TravelAgency.Web.Infrastructure.TokenRefreshCookieEvents;

namespace TravelAgency.IntegrationTests.Web;

/// <summary>
/// Поднимает веб-интерфейс, чьи HTTP-вызовы уходят в настоящий API, развёрнутый в памяти
/// (<see cref="TravelAgencyApiFactory"/>): тесты проходят путь «браузер → Razor Pages → REST API → БД».
/// </summary>
public sealed class TravelAgencyWebFactory : WebApplicationFactory<WebProgram>
{
    public TravelAgencyApiFactory Api { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Api:BaseUrl", "http://localhost/");

        builder.ConfigureTestServices(services =>
        {
            services.AddHttpClient<TravelAgencyApiClient>()
                .ConfigurePrimaryHttpMessageHandler(() => Api.Server.CreateHandler());
            services.AddHttpClient(TokenRefreshCookieEvents.AnonymousClientName)
                .ConfigurePrimaryHttpMessageHandler(() => Api.Server.CreateHandler());
        });
    }

    public HttpClient CreateBrowser(bool followRedirects = true) =>
        CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = followRedirects,
            HandleCookies = true
        });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            Api.Dispose();
    }
}

/// <summary>Помощники для работы с HTML-формами Razor Pages (антифорджери-токен, отправка полей).</summary>
public static partial class BrowserExtensions
{
    public static async Task<string> GetHtmlAsync(this HttpClient browser, string url)
    {
        var response = await browser.GetAsync(url);
        response.StatusCode.Should().Be(HttpStatusCode.OK, $"страница {url} должна открываться");
        return await response.ReadHtmlAsync();
    }

    /// <summary>Текст страницы с раскодированными сущностями и обычными пробелами вместо неразрывных.</summary>
    public static async Task<string> ReadHtmlAsync(this HttpResponseMessage response) =>
        WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()).Replace('\u00A0', ' ');

    /// <summary>Открывает страницу, берёт из неё антифорджери-токен и отправляет форму.</summary>
    public static async Task<HttpResponseMessage> SubmitFormAsync(
        this HttpClient browser,
        string pageUrl,
        string actionUrl,
        IDictionary<string, string> fields)
    {
        var html = await (await browser.GetAsync(pageUrl)).Content.ReadAsStringAsync();
        var token = AntiforgeryToken().Match(html);
        token.Success.Should().BeTrue("форма должна содержать антифорджери-токен");

        var form = new Dictionary<string, string>(fields)
        {
            ["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value)
        };
        return await browser.PostAsync(actionUrl, new FormUrlEncodedContent(form));
    }

    public static Task<HttpResponseMessage> LogInAsync(this HttpClient browser, string email, string password, string? returnUrl = null)
    {
        var url = "/Account/Login" + (returnUrl is null ? "" : "?returnUrl=" + Uri.EscapeDataString(returnUrl));
        return browser.SubmitFormAsync(url, url, new Dictionary<string, string>
        {
            ["Input.Email"] = email,
            ["Input.Password"] = password,
            ["Input.RememberMe"] = "false"
        });
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex AntiforgeryToken();
}
