using System.Net;
using System.Net.Http.Json;
using TravelAgency.Application.Bookings;
using TravelAgency.Application.Common;
using TravelAgency.Application.Tours;
using TravelAgency.Domain.Enums;

namespace TravelAgency.IntegrationTests;

public sealed class BookingsEndpointsTests(TravelAgencyApiFactory factory) : IClassFixture<TravelAgencyApiFactory>
{
    private const string Api = ApiClient.Api;

    private async Task<BookingResponse> BookAsync(HttpClient client, Guid tourId, int seats = 2)
    {
        var response = await client.PostAsJsonAsync($"{Api}/bookings", new CreateBookingRequest(tourId, "Турист Тестов", null, seats));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();
        return await response.ReadAsync<BookingResponse>();
    }

    private async Task<int> SeatsLeftAsync(Guid tourId) =>
        (await (await factory.CreateClient().GetAsync($"{Api}/tours/{tourId}")).ReadAsync<TourResponse>()).AvailableSeats;

    [Fact]
    public async Task Create_Anonymous_Returns401()
    {
        var tour = await factory.SeedTourAsync();

        var response = await factory.CreateClient().PostAsJsonAsync($"{Api}/bookings", new CreateBookingRequest(tour.Id, "Иван", "ivan@test.local", 1));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Create_ReservesSeatsAndPublishesEvent()
    {
        var tour = await factory.SeedTourAsync(price: 750m, seats: 10);
        var (client, auth) = await factory.RegisterCustomerAsync();

        var booking = await BookAsync(client, tour.Id, seats: 3);

        booking.TotalPrice.Should().Be(2250m);
        booking.Status.Should().Be("Pending");
        booking.CustomerEmail.Should().Be(auth.Email);
        booking.TourTitle.Should().Be(tour.Title);
        (await SeatsLeftAsync(tour.Id)).Should().Be(7);
        factory.EventBus.Published.OfType<BookingCreatedEvent>().Should().Contain(e => e.BookingId == booking.Id);
    }

    [Fact]
    public async Task Create_WhenNotEnoughSeats_Returns409()
    {
        var tour = await factory.SeedTourAsync(seats: 1);
        var (client, _) = await factory.RegisterCustomerAsync();

        var response = await client.PostAsJsonAsync($"{Api}/bookings", new CreateBookingRequest(tour.Id, "Иван", null, 2));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await response.ReadErrorCodeAsync()).Should().Be("Tour.NotEnoughSeats");
    }

    [Fact]
    public async Task Create_ForUnknownTour_Returns404()
    {
        var (client, _) = await factory.RegisterCustomerAsync();

        var response = await client.PostAsJsonAsync($"{Api}/bookings", new CreateBookingRequest(Guid.NewGuid(), "Иван", null, 1));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task MyBookings_ReturnsOnlyOwnBookings()
    {
        var tour = await factory.SeedTourAsync();
        var (alice, _) = await factory.RegisterCustomerAsync();
        var (bob, _) = await factory.RegisterCustomerAsync();
        var aliceBooking = await BookAsync(alice, tour.Id, 1);
        await BookAsync(bob, tour.Id, 1);

        var mine = await (await alice.GetAsync($"{Api}/bookings/my")).ReadAsync<List<BookingResponse>>();

        mine.Should().ContainSingle().Which.Id.Should().Be(aliceBooking.Id);
    }

    [Fact]
    public async Task ForeignBooking_IsHiddenFromOtherCustomer()
    {
        var tour = await factory.SeedTourAsync();
        var (alice, _) = await factory.RegisterCustomerAsync();
        var (bob, _) = await factory.RegisterCustomerAsync();
        var booking = await BookAsync(alice, tour.Id);

        (await bob.GetAsync($"{Api}/bookings/{booking.Id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await bob.PostAsync($"{Api}/bookings/{booking.Id}/cancel", null)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await alice.GetAsync($"{Api}/bookings/{booking.Id}")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Cancel_ReturnsSeatsAndSecondCancelReturns409()
    {
        var tour = await factory.SeedTourAsync(seats: 5);
        var (client, _) = await factory.RegisterCustomerAsync();
        var booking = await BookAsync(client, tour.Id, 2);

        var cancelled = await (await client.PostAsync($"{Api}/bookings/{booking.Id}/cancel", null)).ReadAsync<BookingResponse>();
        var again = await client.PostAsync($"{Api}/bookings/{booking.Id}/cancel", null);

        cancelled.Status.Should().Be("Cancelled");
        cancelled.CancelledAtUtc.Should().NotBeNull();
        (await SeatsLeftAsync(tour.Id)).Should().Be(5);
        again.StatusCode.Should().Be(HttpStatusCode.Conflict);
        factory.EventBus.Published.OfType<BookingCancelledEvent>().Should().Contain(e => e.BookingId == booking.Id);
    }

    [Fact]
    public async Task Confirm_OnlyStaffCanConfirm()
    {
        var tour = await factory.SeedTourAsync();
        var (customer, _) = await factory.RegisterCustomerAsync();
        var booking = await BookAsync(customer, tour.Id);
        var agent = await factory.CreateAuthenticatedClientAsync(await factory.SeedUserAsync(UserRole.Agent));

        (await customer.PostAsync($"{Api}/bookings/{booking.Id}/confirm", null)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var confirmed = await (await agent.PostAsync($"{Api}/bookings/{booking.Id}/confirm", null)).ReadAsync<BookingResponse>();

        confirmed.Status.Should().Be("Confirmed");
    }

    [Fact]
    public async Task StaffSearch_FiltersByStatusAndRequiresStaffRole()
    {
        var tour = await factory.SeedTourAsync(title: "Поиск броней");
        var (customer, _) = await factory.RegisterCustomerAsync();
        var booking = await BookAsync(customer, tour.Id);
        await customer.PostAsync($"{Api}/bookings/{booking.Id}/cancel", null);
        var agent = await factory.CreateAuthenticatedClientAsync(await factory.SeedUserAsync(UserRole.Agent));

        (await customer.GetAsync($"{Api}/bookings")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var page = await (await agent.GetAsync($"{Api}/bookings?status=Cancelled&tourId={tour.Id}")).ReadAsync<PagedResult<BookingResponse>>();

        page.Items.Should().ContainSingle(b => b.Id == booking.Id);
        page.Items.Should().OnlyContain(b => b.Status == "Cancelled");
    }

    [Fact]
    public async Task AgentCanBookForAnotherCustomerByEmail()
    {
        var tour = await factory.SeedTourAsync();
        var agent = await factory.CreateAuthenticatedClientAsync(await factory.SeedUserAsync(UserRole.Agent));

        var response = await agent.PostAsJsonAsync($"{Api}/bookings", new CreateBookingRequest(tour.Id, "Клиент Офиса", "Office.Client@test.local", 1));
        var booking = await response.ReadAsync<BookingResponse>();

        booking.CustomerEmail.Should().Be("office.client@test.local");
    }
}
