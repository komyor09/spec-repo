using TravelAgency.Application.Interfaces;
using TravelAgency.Application.Reviews;
using TravelAgency.Domain.Entities;

namespace TravelAgency.UnitTests.Application;

public class ReviewApplicationServiceTests
{
    private readonly ITourRepository _tours = Substitute.For<ITourRepository>();
    private readonly IBookingRepository _bookings = Substitute.For<IBookingRepository>();
    private readonly IReviewRepository _reviews = Substitute.For<IReviewRepository>();
    private readonly ReviewApplicationService _service;
    private readonly Tour _tour = TestData.Tour();

    public ReviewApplicationServiceTests()
    {
        _service = new ReviewApplicationService(_tours, _bookings, _reviews, TestData.Clock());
        _tours.GetByIdAsync(_tour.Id, Arg.Any<CancellationToken>()).Returns(_tour);
    }

    [Fact]
    public async Task Add_WithoutConfirmedBooking_ReturnsForbidden()
    {
        var result = await _service.AddAsync(_tour.Id, new CreateReviewRequest(5, "Супер"), TestData.Customer());

        result.Error.Code.Should().Be("Review.NoConfirmedBooking");
        await _reviews.DidNotReceiveWithAnyArgs().AddAsync(default!);
    }

    [Fact]
    public async Task Add_Twice_ReturnsConflict()
    {
        var user = TestData.Customer();
        _reviews.ExistsAsync(_tour.Id, user.Id, Arg.Any<CancellationToken>()).Returns(true);

        var result = await _service.AddAsync(_tour.Id, new CreateReviewRequest(5, "Супер"), user);

        result.Error.Code.Should().Be("Review.AlreadyExists");
    }

    [Fact]
    public async Task Add_WithConfirmedBooking_SavesReviewAndUpdatesRating()
    {
        var user = TestData.Customer();
        _bookings.HasConfirmedBookingAsync(_tour.Id, user.Id, user.Email, Arg.Any<CancellationToken>()).Returns(true);

        var result = await _service.AddAsync(_tour.Id, new CreateReviewRequest(4, "Хорошо"), user);

        result.IsSuccess.Should().BeTrue();
        result.Value.AuthorName.Should().Be(user.FullName);
        _tour.ReviewsCount.Should().Be(1);
        _tour.AverageRating.Should().Be(4);
        await _reviews.Received(1).AddAsync(Arg.Any<Review>(), Arg.Any<CancellationToken>());
        await _tours.Received(1).UpdateAsync(_tour, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Add_WithInvalidRating_ReturnsValidationErrorAndKeepsRating()
    {
        var user = TestData.Customer();
        _bookings.HasConfirmedBookingAsync(_tour.Id, user.Id, user.Email, Arg.Any<CancellationToken>()).Returns(true);

        var result = await _service.AddAsync(_tour.Id, new CreateReviewRequest(9, null), user);

        result.Error.Code.Should().Be("Review.InvalidRating");
        _tour.ReviewsCount.Should().Be(0);
    }

    [Fact]
    public async Task CheckEligibility_ReportsReason()
    {
        var result = await _service.CheckEligibilityAsync(_tour.Id, TestData.Customer());

        result.Value.CanReview.Should().BeFalse();
        result.Value.Reason.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GetForTour_UnknownTour_ReturnsNotFound()
    {
        var result = await _service.GetForTourAsync(Guid.NewGuid(), 1, 10);

        result.Error.Code.Should().Be("Tour.NotFound");
    }
}
