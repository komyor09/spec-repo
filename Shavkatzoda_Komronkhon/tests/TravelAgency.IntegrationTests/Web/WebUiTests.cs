using System.Net;
using TravelAgency.Domain.Enums;

namespace TravelAgency.IntegrationTests.Web;

public sealed class WebUiTests : IDisposable
{
    private readonly TravelAgencyWebFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task HomePage_ShowsToursFromApi()
    {
        await _factory.Api.SeedTourAsync(title: "Огни Дубая");
        var browser = _factory.CreateBrowser();

        var html = await browser.GetHtmlAsync("/");

        html.Should().Contain("Огни Дубая").And.Contain("Safar");
    }

    [Fact]
    public async Task Catalog_FiltersToursBySearchText()
    {
        await _factory.Api.SeedTourAsync(title: "Вечный Рим", destination: "Италия");
        await _factory.Api.SeedTourAsync(title: "Огни Дубая", destination: "ОАЭ");
        var browser = _factory.CreateBrowser();

        var html = await browser.GetHtmlAsync("/Tours?q=" + Uri.EscapeDataString("Рим"));

        html.Should().Contain("Вечный Рим").And.NotContain("Огни Дубая");
    }

    [Fact]
    public async Task TourDetails_ForUnknownTour_Returns404Page()
    {
        var browser = _factory.CreateBrowser();

        var response = await browser.GetAsync($"/Tours/Details/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await response.ReadHtmlAsync()).Should().Contain("Такой страницы нет");
    }

    [Fact]
    public async Task MyBookings_ForAnonymousUser_RedirectsToLogin()
    {
        var browser = _factory.CreateBrowser(followRedirects: false);

        var response = await browser.GetAsync("/Bookings");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("/Account/Login");
    }

    [Fact]
    public async Task Login_WithWrongPassword_ShowsError()
    {
        var user = await _factory.Api.SeedUserAsync(UserRole.Customer);
        var browser = _factory.CreateBrowser();

        var response = await browser.LogInAsync(user.Email, "WrongPassword1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = await response.ReadHtmlAsync();
        html.Should().Contain("С возвращением!", "пользователь остаётся на странице входа");
        html.Should().Contain("validation-summary-errors");
    }

    [Fact]
    public async Task Register_CreatesCustomerAndSignsIn()
    {
        var browser = _factory.CreateBrowser();

        var response = await browser.SubmitFormAsync("/Account/Register", "/Account/Register", new Dictionary<string, string>
        {
            ["Input.FullName"] = "Анна Петрова",
            ["Input.Email"] = "anna@example.test",
            ["Input.Password"] = "Travel2026",
            ["Input.ConfirmPassword"] = "Travel2026"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = await response.ReadHtmlAsync();
        html.Should().Contain("Аккаунт создан").And.Contain("Анна Петрова");
    }

    [Fact]
    public async Task Customer_CanBookTour_AndSeeItInMyBookings()
    {
        var tour = await _factory.Api.SeedTourAsync(title: "Памир: по Крыше мира", price: 980m, seats: 12);
        var customer = await _factory.Api.SeedUserAsync(UserRole.Customer);
        var browser = _factory.CreateBrowser();
        (await browser.LogInAsync(customer.Email, TravelAgencyApiFactory.Password)).StatusCode.Should().Be(HttpStatusCode.OK);

        var detailsUrl = $"/Tours/Details/{tour.Id}";
        var response = await browser.SubmitFormAsync(detailsUrl, $"{detailsUrl}?handler=Book", new Dictionary<string, string>
        {
            ["Booking.CustomerName"] = "Демо Турист",
            ["Booking.Seats"] = "3"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.RequestMessage!.RequestUri!.AbsolutePath.Should().StartWith("/Bookings/Details/");
        var bookingHtml = await response.ReadHtmlAsync();
        bookingHtml.Should().Contain("Ожидает подтверждения").And.Contain("$2 940");

        var myBookings = await browser.GetHtmlAsync("/Bookings");
        myBookings.Should().Contain("Памир: по Крыше мира");

        var remainingSeats = await _factory.Api.WithDbAsync(async db =>
            (await db.Tours.FindAsync(tour.Id))!.AvailableSeats);
        remainingSeats.Should().Be(9);
    }

    [Fact]
    public async Task Customer_CannotOpenAdminPanel()
    {
        var customer = await _factory.Api.SeedUserAsync(UserRole.Customer);
        var browser = _factory.CreateBrowser();
        await browser.LogInAsync(customer.Email, TravelAgencyApiFactory.Password);

        var response = await browser.GetAsync("/Admin");

        response.RequestMessage!.RequestUri!.AbsolutePath.Should().Be("/Account/AccessDenied");
    }

    [Fact]
    public async Task Agent_SeesDashboard_ButNotUserManagement()
    {
        var agent = await _factory.Api.SeedUserAsync(UserRole.Agent);
        var browser = _factory.CreateBrowser();
        await browser.LogInAsync(agent.Email, TravelAgencyApiFactory.Password);

        var dashboard = await browser.GetHtmlAsync("/Admin");
        dashboard.Should().Contain("Панель управления").And.Contain("Лидеры продаж");

        var users = await browser.GetAsync("/Admin/Users");
        users.RequestMessage!.RequestUri!.AbsolutePath.Should().Be("/Account/AccessDenied");
    }

    [Fact]
    public async Task Admin_CanCreateTour_ThroughTheForm()
    {
        var admin = await _factory.Api.SeedUserAsync(UserRole.Admin);
        var browser = _factory.CreateBrowser();
        await browser.LogInAsync(admin.Email, TravelAgencyApiFactory.Password);
        var start = DateTime.UtcNow.Date.AddDays(40);

        var response = await browser.SubmitFormAsync("/Admin/Tours/Edit", "/Admin/Tours/Edit", new Dictionary<string, string>
        {
            ["Input.Title"] = "Самарканд и Бухара",
            ["Input.Destination"] = "Узбекистан",
            ["Input.Description"] = "Шёлковый путь за неделю",
            ["Input.Price"] = "890",
            ["Input.AvailableSeats"] = "14",
            ["Input.StartDate"] = start.ToString("yyyy-MM-dd"),
            ["Input.EndDate"] = start.AddDays(7).ToString("yyyy-MM-dd")
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.ReadHtmlAsync()).Should().Contain("Тур «Самарканд и Бухара» создан");
        var created = await _factory.Api.WithDbAsync(db => Task.FromResult(db.Tours.Single(t => t.Title == "Самарканд и Бухара")));
        created.Price.Should().Be(890m);
        created.DurationDays.Should().Be(7);
    }
}
