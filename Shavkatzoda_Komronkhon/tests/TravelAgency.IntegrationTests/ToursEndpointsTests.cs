using System.Net;
using System.Net.Http.Json;
using TravelAgency.Application.Common;
using TravelAgency.Application.Tours;
using TravelAgency.Domain.Enums;

namespace TravelAgency.IntegrationTests;

public sealed class ToursEndpointsTests : IClassFixture<TravelAgencyApiFactory>, IAsyncLifetime
{
    private const string Api = ApiClient.Api;
    private readonly TravelAgencyApiFactory _factory;

    public ToursEndpointsTests(TravelAgencyApiFactory factory) => _factory = factory;

    public async Task InitializeAsync()
    {
        var alreadySeeded = await _factory.WithDbAsync(db => Task.FromResult(db.Tours.Any()));
        if (alreadySeeded)
            return;

        await _factory.SeedTourAsync("Огни Дубая", "ОАЭ", 1290m, startsInDays: 20);
        await _factory.SeedTourAsync("Пляжи Шарджи", "ОАЭ", 690m, startsInDays: 40, description: "Море и солнце");
        await _factory.SeedTourAsync("Вечный Рим", "Италия", 1190m, startsInDays: 10);
        await _factory.SeedTourAsync("Токио", "Япония", 2890m, seats: 1, startsInDays: 60);
        await _factory.SeedTourAsync("Скрытый тур", "Италия", 500m, isActive: false);
        await _factory.SeedTourAsync("Прошедший тур", "Италия", 400m, startsInDays: -10);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Search_Anonymous_ReturnsOnlyActiveUpcomingToursSortedByDate()
    {
        var page = await (await _factory.CreateClient().GetAsync($"{Api}/tours?pageSize=50")).ReadAsync<PagedResult<TourResponse>>();

        page.Items.Should().OnlyContain(t => t.IsActive && t.StartDate > DateTime.UtcNow);
        page.Items.Select(t => t.Title).Should().NotContain(["Скрытый тур", "Прошедший тур"]);
        page.Items.Should().BeInAscendingOrder(t => t.StartDate);
    }

    [Fact]
    public async Task Search_WithFiltersAndPriceSort_ReturnsMatchingTours()
    {
        var page = await (await _factory.CreateClient().GetAsync($"{Api}/tours?destination=ОАЭ&maxPrice=1500&sortBy=PriceAsc"))
            .ReadAsync<PagedResult<TourResponse>>();

        page.Items.Select(t => t.Title).Should().Equal("Пляжи Шарджи", "Огни Дубая");
    }

    [Fact]
    public async Task Search_ByTextInDescription_FindsTour()
    {
        var page = await (await _factory.CreateClient().GetAsync($"{Api}/tours?search=море"))
            .ReadAsync<PagedResult<TourResponse>>();

        page.Items.Should().ContainSingle(t => t.Title == "Пляжи Шарджи");
    }

    [Fact]
    public async Task Search_WithMinSeats_ExcludesToursWithoutEnoughSeats()
    {
        var page = await (await _factory.CreateClient().GetAsync($"{Api}/tours?minSeats=2&pageSize=50"))
            .ReadAsync<PagedResult<TourResponse>>();

        page.Items.Should().NotContain(t => t.Title == "Токио");
    }

    [Fact]
    public async Task Search_Paging_ReturnsPageMetadata()
    {
        var page = await (await _factory.CreateClient().GetAsync($"{Api}/tours?page=2&pageSize=2"))
            .ReadAsync<PagedResult<TourResponse>>();

        page.Page.Should().Be(2);
        page.PageSize.Should().Be(2);
        page.TotalCount.Should().BeGreaterThanOrEqualTo(4);
        page.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task Search_WithInvalidPriceRange_Returns400()
    {
        var response = await _factory.CreateClient().GetAsync($"{Api}/tours?minPrice=900&maxPrice=100");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Search_AsAgentWithIncludeInactive_ReturnsHiddenTours()
    {
        var agent = await _factory.CreateAuthenticatedClientAsync(await _factory.SeedUserAsync(UserRole.Agent));

        var page = await (await agent.GetAsync($"{Api}/tours?includeInactive=true&includePast=true&pageSize=100"))
            .ReadAsync<PagedResult<TourResponse>>();

        page.Items.Select(t => t.Title).Should().Contain(["Скрытый тур", "Прошедший тур"]);
    }

    [Fact]
    public async Task Destinations_ReturnsDistinctActiveDestinations()
    {
        var destinations = await (await _factory.CreateClient().GetAsync($"{Api}/tours/destinations")).ReadAsync<List<string>>();

        destinations.Should().Contain(["ОАЭ", "Италия", "Япония"]).And.OnlyHaveUniqueItems();
    }

    [Fact]
    public async Task Create_Anonymous_Returns401_AndCustomer_Returns403()
    {
        var request = new CreateTourRequest("Новый", "Грузия", 500m, 10, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(15));
        var (customer, _) = await _factory.RegisterCustomerAsync();

        (await _factory.CreateClient().PostAsJsonAsync($"{Api}/tours", request)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await customer.PostAsJsonAsync($"{Api}/tours", request)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task AgentCanCreateUpdateAndDeactivateTour()
    {
        var agent = await _factory.CreateAuthenticatedClientAsync(await _factory.SeedUserAsync(UserRole.Agent));
        var start = DateTime.UtcNow.Date.AddDays(15);

        var createResponse = await agent.PostAsJsonAsync($"{Api}/tours",
            new CreateTourRequest("Горная Грузия", "Грузия", 800m, 12, start, start.AddDays(6), "Казбеги и Тбилиси", "https://example.com/georgia.jpg"));
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.ReadAsync<TourResponse>();

        var updated = await (await agent.PutAsJsonAsync($"{Api}/tours/{created.Id}",
            new UpdateTourRequest("Горная Грузия+", "Грузия", 850m, 14, start, start.AddDays(7), "Обновлено")))
            .ReadAsync<TourResponse>();
        updated.Price.Should().Be(850m);
        updated.DurationDays.Should().Be(7);

        (await agent.PostAsync($"{Api}/tours/{created.Id}/deactivate", null)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _factory.CreateClient().GetAsync($"{Api}/tours/{created.Id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreatedTour_AppearsInCachedCatalogImmediately()
    {
        var client = _factory.CreateClient();
        await client.GetAsync($"{Api}/tours?destination=Армения"); // прогреваем кеш пустым результатом
        var agent = await _factory.CreateAuthenticatedClientAsync(await _factory.SeedUserAsync(UserRole.Agent));
        var start = DateTime.UtcNow.Date.AddDays(20);
        await agent.PostAsJsonAsync($"{Api}/tours", new CreateTourRequest("Ереван", "Армения", 600m, 10, start, start.AddDays(4)));

        var page = await (await client.GetAsync($"{Api}/tours?destination=Армения")).ReadAsync<PagedResult<TourResponse>>();

        page.Items.Should().ContainSingle(t => t.Title == "Ереван");
    }

    [Fact]
    public async Task Create_WithInvalidData_ReturnsProblemDetailsWithCode()
    {
        var agent = await _factory.CreateAuthenticatedClientAsync(await _factory.SeedUserAsync(UserRole.Agent));

        var response = await agent.PostAsJsonAsync($"{Api}/tours",
            new CreateTourRequest("Тур", "Куда-то", -10m, 5, DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(6)));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.ReadErrorCodeAsync()).Should().Be("Tour.InvalidPrice");
    }

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var response = await _factory.CreateClient().GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Be("Healthy");
    }
}
