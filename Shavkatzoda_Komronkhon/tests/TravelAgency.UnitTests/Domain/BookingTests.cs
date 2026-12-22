using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.UnitTests.Domain;

public class BookingTests
{
    [Fact]
    public void Create_WithValidData_ReservesSeatsAndCalculatesTotal()
    {
        var tour = TestData.Tour(price: 1200m, seats: 10);
        var userId = Guid.NewGuid();

        var result = Booking.Create(tour, userId, " Иван ", " Ivan@Example.COM ", 3, TestData.Now);

        result.IsSuccess.Should().BeTrue();
        var booking = result.Value;
        booking.TotalPrice.Should().Be(3600m);
        booking.Status.Should().Be(BookingStatus.Pending);
        booking.CustomerName.Should().Be("Иван");
        booking.CustomerEmail.Should().Be("ivan@example.com");
        booking.UserId.Should().Be(userId);
        tour.AvailableSeats.Should().Be(7);
    }

    [Theory]
    [InlineData("", "a@b.com", "Booking.InvalidCustomer")]
    [InlineData("Иван", "no-at-sign", "Booking.InvalidEmail")]
    [InlineData("Иван", "a@b", "Booking.InvalidEmail")]
    public void Create_WithInvalidCustomer_ReturnsErrorAndDoesNotReserve(string name, string email, string expectedCode)
    {
        var tour = TestData.Tour(seats: 10);

        var result = Booking.Create(tour, null, name, email, 2, TestData.Now);

        result.Error.Code.Should().Be(expectedCode);
        tour.AvailableSeats.Should().Be(10);
    }

    [Fact]
    public void Create_WhenTooManySeats_ReturnsError()
    {
        var tour = TestData.Tour(seats: 100);

        var result = Booking.Create(tour, null, "Иван", "a@b.com", Booking.MaxSeatsPerBooking + 1, TestData.Now);

        result.Error.Code.Should().Be("Booking.TooManySeats");
    }

    [Fact]
    public void Create_WhenTourAlreadyStarted_ReturnsConflict()
    {
        var tour = TestData.Tour(startsInDays: -1);

        var result = Booking.Create(tour, null, "Иван", "a@b.com", 1, TestData.Now);

        result.Error.Code.Should().Be("Booking.TourAlreadyStarted");
    }

    [Fact]
    public void Cancel_ReturnsSeatsToTour()
    {
        var tour = TestData.Tour(seats: 10);
        var booking = TestData.Booking(tour, TestData.Customer(), seats: 4);

        var result = booking.Cancel(tour, TestData.Now);

        result.IsSuccess.Should().BeTrue();
        booking.Status.Should().Be(BookingStatus.Cancelled);
        booking.CancelledAtUtc.Should().Be(TestData.Now);
        tour.AvailableSeats.Should().Be(10);
    }

    [Fact]
    public void Cancel_Twice_ReturnsConflictAndDoesNotReturnSeatsAgain()
    {
        var tour = TestData.Tour(seats: 10);
        var booking = TestData.Booking(tour, TestData.Customer(), seats: 4);
        booking.Cancel(tour, TestData.Now);

        var result = booking.Cancel(tour, TestData.Now);

        result.Error.Code.Should().Be("Booking.AlreadyCancelled");
        tour.AvailableSeats.Should().Be(10);
    }

    [Fact]
    public void Cancel_AfterTourStarted_ReturnsConflict()
    {
        var tour = TestData.Tour(startsInDays: 2);
        var booking = TestData.Booking(tour, TestData.Customer());

        var result = booking.Cancel(tour, TestData.Now.AddDays(3));

        result.Error.Code.Should().Be("Booking.TourAlreadyStarted");
        booking.Status.Should().Be(BookingStatus.Pending);
    }

    [Fact]
    public void Cancel_WithForeignTour_Throws()
    {
        var tour = TestData.Tour();
        var booking = TestData.Booking(tour, TestData.Customer());

        var act = () => booking.Cancel(TestData.Tour(), TestData.Now);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Confirm_PendingBooking_Succeeds()
    {
        var booking = TestData.Booking(TestData.Tour(), TestData.Customer());

        booking.Confirm().IsSuccess.Should().BeTrue();

        booking.Status.Should().Be(BookingStatus.Confirmed);
    }

    [Fact]
    public void Confirm_CancelledBooking_ReturnsConflict()
    {
        var tour = TestData.Tour();
        var booking = TestData.Booking(tour, TestData.Customer());
        booking.Cancel(tour, TestData.Now);

        booking.Confirm().Error.Code.Should().Be("Booking.AlreadyCancelled");
    }

    [Fact]
    public void Confirm_Twice_ReturnsConflict()
    {
        var booking = TestData.Booking(TestData.Tour(), TestData.Customer());
        booking.Confirm();

        booking.Confirm().Error.Code.Should().Be("Booking.AlreadyConfirmed");
    }

    [Fact]
    public void BelongsTo_MatchesByUserIdOrEmail()
    {
        var owner = TestData.Customer("owner@example.com");
        var booking = TestData.Booking(TestData.Tour(), owner);

        booking.BelongsTo(owner.Id, "other@example.com").Should().BeTrue();
        booking.BelongsTo(Guid.NewGuid(), "OWNER@example.com").Should().BeTrue();
        booking.BelongsTo(Guid.NewGuid(), "stranger@example.com").Should().BeFalse();
    }
}
