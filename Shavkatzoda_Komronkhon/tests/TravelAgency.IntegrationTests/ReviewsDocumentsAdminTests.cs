using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using TravelAgency.Application.Bookings;
using TravelAgency.Application.Common;
using TravelAgency.Application.Dashboard;
using TravelAgency.Application.Documents;
using TravelAgency.Application.Reviews;
using TravelAgency.Application.Tours;
using TravelAgency.Application.Users;
using TravelAgency.Domain.Enums;

namespace TravelAgency.IntegrationTests;

public sealed class ReviewsDocumentsAdminTests(TravelAgencyApiFactory factory) : IClassFixture<TravelAgencyApiFactory>
{
    private const string Api = ApiClient.Api;

    private async Task<(HttpClient Customer, BookingResponse Booking)> CustomerWithBookingAsync(Guid tourId, bool confirm)
    {
        var (customer, _) = await factory.RegisterCustomerAsync();
        var booking = await (await customer.PostAsJsonAsync($"{Api}/bookings", new CreateBookingRequest(tourId, "Турист", null, 1)))
            .ReadAsync<BookingResponse>();

        if (confirm)
        {
            var agent = await factory.CreateAuthenticatedClientAsync(await factory.SeedUserAsync(UserRole.Agent));
            await agent.PostAsync($"{Api}/bookings/{booking.Id}/confirm", null);
        }

        return (customer, booking);
    }

    [Fact]
    public async Task Review_WithoutConfirmedBooking_Returns403()
    {
        var tour = await factory.SeedTourAsync();
        var (customer, _) = await CustomerWithBookingAsync(tour.Id, confirm: false);

        var eligibility = await (await customer.GetAsync($"{Api}/tours/{tour.Id}/reviews/eligibility")).ReadAsync<ReviewEligibilityResponse>();
        var response = await customer.PostAsJsonAsync($"{Api}/tours/{tour.Id}/reviews", new CreateReviewRequest(5, "Супер"));

        eligibility.CanReview.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Review_WithConfirmedBooking_UpdatesTourRatingAndAppearsInList()
    {
        var tour = await factory.SeedTourAsync();
        var (first, _) = await CustomerWithBookingAsync(tour.Id, confirm: true);
        var (second, _) = await CustomerWithBookingAsync(tour.Id, confirm: true);

        (await first.PostAsJsonAsync($"{Api}/tours/{tour.Id}/reviews", new CreateReviewRequest(5, "Лучший отпуск!"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await second.PostAsJsonAsync($"{Api}/tours/{tour.Id}/reviews", new CreateReviewRequest(4, "Хорошо"))).StatusCode.Should().Be(HttpStatusCode.OK);
        var duplicate = await first.PostAsJsonAsync($"{Api}/tours/{tour.Id}/reviews", new CreateReviewRequest(1, "Передумал"));

        duplicate.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var tourResponse = await (await factory.CreateClient().GetAsync($"{Api}/tours/{tour.Id}")).ReadAsync<TourResponse>();
        tourResponse.ReviewsCount.Should().Be(2);
        tourResponse.AverageRating.Should().Be(4.5);

        var reviews = await (await factory.CreateClient().GetAsync($"{Api}/tours/{tour.Id}/reviews")).ReadAsync<PagedResult<ReviewResponse>>();
        reviews.Items.Should().HaveCount(2);
        reviews.Items[0].Comment.Should().Be("Хорошо");
    }

    [Fact]
    public async Task Documents_UploadDownloadAndOwnershipChecks()
    {
        var tour = await factory.SeedTourAsync();
        var (owner, booking) = await CustomerWithBookingAsync(tour.Id, confirm: false);
        var (stranger, _) = await factory.RegisterCustomerAsync();
        var pdf = Encoding.ASCII.GetBytes("%PDF-1.4 test passport");

        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(pdf);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        form.Add(file, "file", "passport.pdf");

        var uploaded = await (await owner.PostAsync($"{Api}/documents/bookings/{booking.Id}/upload?category=PassportScan", form))
            .ReadAsync<DocumentMetadataResponse>();
        uploaded.FileName.Should().Be("passport.pdf");

        var list = await (await owner.GetAsync($"{Api}/documents/bookings/{booking.Id}")).ReadAsync<List<DocumentMetadataResponse>>();
        list.Should().ContainSingle(d => d.Id == uploaded.Id);

        var download = await owner.GetAsync($"{Api}/documents/{uploaded.Id}/download");
        download.StatusCode.Should().Be(HttpStatusCode.OK);
        (await download.Content.ReadAsByteArrayAsync()).Should().Equal(pdf);

        (await stranger.GetAsync($"{Api}/documents/{uploaded.Id}/download")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await stranger.GetAsync($"{Api}/documents/bookings/{booking.Id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Documents_RejectsFakeFileType()
    {
        var tour = await factory.SeedTourAsync();
        var (owner, booking) = await CustomerWithBookingAsync(tour.Id, confirm: false);

        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.ASCII.GetBytes("<script>alert(1)</script>"));
        file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        form.Add(file, "file", "evil.pdf");

        var response = await owner.PostAsync($"{Api}/documents/bookings/{booking.Id}/upload", form);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.ReadErrorCodeAsync()).Should().Be("Document.UnsupportedType");
    }

    [Fact]
    public async Task Documents_GenerateVoucher_ProducesDownloadablePdf()
    {
        var tour = await factory.SeedTourAsync();
        var (owner, booking) = await CustomerWithBookingAsync(tour.Id, confirm: true);

        var voucher = await (await owner.PostAsync($"{Api}/documents/bookings/{booking.Id}/generate-voucher", null))
            .ReadAsync<DocumentMetadataResponse>();
        var bytes = await (await owner.GetAsync($"{Api}/documents/{voucher.Id}/download")).Content.ReadAsByteArrayAsync();

        voucher.Category.Should().Be("BookingVoucher");
        Encoding.ASCII.GetString(bytes, 0, 4).Should().Be("%PDF");
    }

    [Fact]
    public async Task Users_AdminCanChangeRole_AgentCannotAccess()
    {
        var admin = await factory.CreateAuthenticatedClientAsync(await factory.SeedUserAsync(UserRole.Admin));
        var agent = await factory.CreateAuthenticatedClientAsync(await factory.SeedUserAsync(UserRole.Agent));
        var (_, customerAuth) = await factory.RegisterCustomerAsync();

        (await agent.GetAsync($"{Api}/users")).StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var users = await (await admin.GetAsync($"{Api}/users?search={customerAuth.Email}")).ReadAsync<PagedResult<UserResponse>>();
        users.Items.Should().ContainSingle(u => u.Email == customerAuth.Email);

        var promoted = await (await admin.PutAsJsonAsync($"{Api}/users/{customerAuth.UserId}/role", new ChangeUserRoleRequest("Agent")))
            .ReadAsync<UserResponse>();
        promoted.Role.Should().Be("Agent");
    }

    [Fact]
    public async Task Dashboard_ReturnsStatisticsForStaff()
    {
        var tour = await factory.SeedTourAsync(title: "Статистика", price: 1000m);
        await CustomerWithBookingAsync(tour.Id, confirm: true);
        var agent = await factory.CreateAuthenticatedClientAsync(await factory.SeedUserAsync(UserRole.Agent));
        var (customer, _) = await factory.RegisterCustomerAsync();

        (await customer.GetAsync($"{Api}/dashboard")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var stats = await (await agent.GetAsync($"{Api}/dashboard")).ReadAsync<BookingStatistics>();

        stats.ConfirmedBookings.Should().BeGreaterThanOrEqualTo(1);
        stats.ConfirmedRevenue.Should().BeGreaterThanOrEqualTo(1000m);
        stats.ActiveTours.Should().BeGreaterThanOrEqualTo(1);
        stats.TopTours.Should().NotBeEmpty();
    }
}
