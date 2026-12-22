using TravelAgency.Domain.Entities;

namespace TravelAgency.UnitTests.Domain;

public class TourTests
{
    [Fact]
    public void Create_WithValidData_ReturnsActiveTourWithTrimmedValues()
    {
        var result = Tour.Create("  Dubai  ", " ОАЭ ", 500m, 5, TestData.Now, TestData.Now.AddDays(3), " desc ", " https://img.example/a.jpg ");

        result.IsSuccess.Should().BeTrue();
        var tour = result.Value;
        tour.Title.Should().Be("Dubai");
        tour.Destination.Should().Be("ОАЭ");
        tour.Description.Should().Be("desc");
        tour.ImageUrl.Should().Be("https://img.example/a.jpg");
        tour.IsActive.Should().BeTrue();
        tour.DurationDays.Should().Be(3);
    }

    [Theory]
    [InlineData("", "ОАЭ", 100, 1, "Tour.InvalidTitle")]
    [InlineData("Dubai", " ", 100, 1, "Tour.InvalidDestination")]
    [InlineData("Dubai", "ОАЭ", 0, 1, "Tour.InvalidPrice")]
    [InlineData("Dubai", "ОАЭ", -5, 1, "Tour.InvalidPrice")]
    [InlineData("Dubai", "ОАЭ", 100, -1, "Tour.InvalidSeats")]
    public void Create_WithInvalidData_ReturnsValidationError(string title, string destination, decimal price, int seats, string expectedCode)
    {
        var result = Tour.Create(title, destination, price, seats, TestData.Now, TestData.Now.AddDays(2));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(expectedCode);
    }

    [Fact]
    public void Create_WhenStartDateNotBeforeEndDate_ReturnsError()
    {
        var result = Tour.Create("Dubai", "ОАЭ", 100m, 5, TestData.Now, TestData.Now);

        result.Error.Code.Should().Be("Tour.InvalidDates");
    }

    [Theory]
    [InlineData("ftp://example.com/a.jpg")]
    [InlineData("not-a-url")]
    [InlineData("javascript:alert(1)")]
    public void Create_WithUnsafeImageUrl_ReturnsError(string imageUrl)
    {
        var result = Tour.Create("Dubai", "ОАЭ", 100m, 5, TestData.Now, TestData.Now.AddDays(1), imageUrl: imageUrl);

        result.Error.Code.Should().Be("Tour.InvalidImageUrl");
    }

    [Fact]
    public void ReserveSeats_WhenRequestedSeatsExceedAvailable_ReturnsConflictAndKeepsSeats()
    {
        var tour = TestData.Tour(seats: 3);

        var result = tour.ReserveSeats(5);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Tour.NotEnoughSeats");
        tour.AvailableSeats.Should().Be(3);
    }

    [Fact]
    public void ReserveSeats_WithValidCount_DecreasesAvailableSeats()
    {
        var tour = TestData.Tour(seats: 5);

        tour.ReserveSeats(2).IsSuccess.Should().BeTrue();

        tour.AvailableSeats.Should().Be(3);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReserveSeats_WithNonPositiveCount_ReturnsValidationError(int count)
    {
        var tour = TestData.Tour();

        tour.ReserveSeats(count).Error.Code.Should().Be("Tour.InvalidSeatCount");
    }

    [Fact]
    public void ReserveSeats_WhenTourInactive_ReturnsConflict()
    {
        var tour = TestData.Tour();
        tour.Deactivate();

        tour.ReserveSeats(1).Error.Code.Should().Be("Tour.Inactive");
    }

    [Fact]
    public void ReleaseSeats_IncreasesAvailableSeats()
    {
        var tour = TestData.Tour(seats: 2);

        tour.ReleaseSeats(3).IsSuccess.Should().BeTrue();

        tour.AvailableSeats.Should().Be(5);
    }

    [Fact]
    public void Update_WithInvalidData_DoesNotChangeTour()
    {
        var tour = TestData.Tour(price: 1000m);

        var result = tour.Update("New", "Dest", -1m, 5, tour.StartDate, tour.EndDate, null, null);

        result.IsFailure.Should().BeTrue();
        tour.Price.Should().Be(1000m);
        tour.Title.Should().Be("Imperial Dubai");
    }

    [Fact]
    public void Update_WithValidData_ChangesTour()
    {
        var tour = TestData.Tour();

        var result = tour.Update("Новый тур", "Турция", 750m, 15, TestData.Now.AddDays(1), TestData.Now.AddDays(4), "Новое описание", null);

        result.IsSuccess.Should().BeTrue();
        tour.Title.Should().Be("Новый тур");
        tour.Price.Should().Be(750m);
        tour.AvailableSeats.Should().Be(15);
        tour.ImageUrl.Should().BeNull();
    }

    [Fact]
    public void AddRating_RecalculatesAverage()
    {
        var tour = TestData.Tour();

        tour.AddRating(5);
        tour.AddRating(4);
        tour.AddRating(3);

        tour.ReviewsCount.Should().Be(3);
        tour.AverageRating.Should().BeApproximately(4.0, 0.0001);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void AddRating_OutOfRange_Throws(int rating)
    {
        var tour = TestData.Tour();

        var act = () => tour.AddRating(rating);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void HasStarted_ComparesStartDateWithCurrentTime()
    {
        var tour = TestData.Tour(startsInDays: 1);

        tour.HasStarted(TestData.Now).Should().BeFalse();
        tour.HasStarted(TestData.Now.AddDays(1)).Should().BeTrue();
    }
}
