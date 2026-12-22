using TravelAgency.Application.Common;
using TravelAgency.Application.Interfaces;
using TravelAgency.Application.Tours;
using TravelAgency.Domain.Entities;

namespace TravelAgency.UnitTests.Application;

public class TourApplicationServiceTests
{
    private readonly ITourRepository _tours = Substitute.For<ITourRepository>();
    private readonly TourApplicationService _service;

    public TourApplicationServiceTests()
    {
        _service = new TourApplicationService(_tours, TestData.Clock());
        _tours.SearchAsync(Arg.Any<TourSearchCriteria>(), Arg.Any<CancellationToken>())
            .Returns(ci => PagedResult<Tour>.Empty(ci.Arg<TourSearchCriteria>().Page, ci.Arg<TourSearchCriteria>().PageSize));
    }

    [Fact]
    public async Task Search_ForCustomer_HidesInactiveAndPastTours()
    {
        await _service.SearchAsync(new TourQuery { IncludeInactive = true, IncludePast = true }, callerIsStaff: false);

        await _tours.Received(1).SearchAsync(
            Arg.Is<TourSearchCriteria>(c => !c.IncludeInactive && c.NotStartedBeforeUtc == TestData.Now),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Search_ForStaff_CanIncludeInactiveAndPastTours()
    {
        await _service.SearchAsync(new TourQuery { IncludeInactive = true, IncludePast = true }, callerIsStaff: true);

        await _tours.Received(1).SearchAsync(
            Arg.Is<TourSearchCriteria>(c => c.IncludeInactive && c.NotStartedBeforeUtc == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Search_TrimsTextAndNormalizesPaging()
    {
        await _service.SearchAsync(new TourQuery { Search = "  море ", Destination = " ", Page = 0, PageSize = 0 }, false);

        await _tours.Received(1).SearchAsync(
            Arg.Is<TourSearchCriteria>(c => c.Search == "море" && c.Destination == null && c.Page == 1 && c.PageSize == 1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Search_WithInvertedPriceRange_ReturnsValidationError()
    {
        var result = await _service.SearchAsync(new TourQuery { MinPrice = 500, MaxPrice = 100 }, false);

        result.Error.Code.Should().Be("Tour.InvalidPriceRange");
    }

    [Fact]
    public async Task Search_WithInvertedDateRange_ReturnsValidationError()
    {
        var result = await _service.SearchAsync(new TourQuery { StartFrom = TestData.Now.AddDays(5), StartTo = TestData.Now }, false);

        result.Error.Code.Should().Be("Tour.InvalidDateRange");
    }

    [Fact]
    public async Task GetById_InactiveTourForCustomer_ReturnsNotFound()
    {
        var tour = TestData.Tour();
        tour.Deactivate();
        _tours.GetByIdAsync(tour.Id, Arg.Any<CancellationToken>()).Returns(tour);

        (await _service.GetByIdAsync(tour.Id, callerIsStaff: false)).Error.Code.Should().Be("Tour.NotFound");
        (await _service.GetByIdAsync(tour.Id, callerIsStaff: true)).IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Create_WithInvalidRequest_DoesNotPersist()
    {
        var request = new CreateTourRequest("", "ОАЭ", 100m, 5, TestData.Now, TestData.Now.AddDays(2));

        var result = await _service.CreateAsync(request);

        result.Error.Code.Should().Be("Tour.InvalidTitle");
        await _tours.DidNotReceiveWithAnyArgs().AddAsync(default!);
    }

    [Fact]
    public async Task Create_WithNegativeSeats_ReturnsValidationError()
    {
        var request = new CreateTourRequest("Dubai", "ОАЭ", 100m, -3, TestData.Now, TestData.Now.AddDays(2));

        (await _service.CreateAsync(request)).Error.Code.Should().Be("Tour.InvalidSeats");
    }

    [Fact]
    public async Task Create_WithValidRequest_PersistsAndReturnsTour()
    {
        var request = new CreateTourRequest("Dubai", "ОАЭ", 100m, 5, TestData.Now, TestData.Now.AddDays(2), "Описание");

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Dubai");
        await _tours.Received(1).AddAsync(Arg.Is<Tour>(t => t.Id == result.Value.Id), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_WhenConcurrencyConflict_ReturnsConflict()
    {
        var tour = TestData.Tour();
        _tours.GetByIdAsync(tour.Id, Arg.Any<CancellationToken>()).Returns(tour);
        _tours.UpdateAsync(tour, Arg.Any<CancellationToken>()).Returns<Task>(_ => throw new ConcurrencyConflictException("x"));

        var result = await _service.UpdateAsync(tour.Id, new UpdateTourRequest("T", "D", 10m, 1, TestData.Now, TestData.Now.AddDays(1)));

        result.Error.Code.Should().Be("Tour.ConcurrencyConflict");
    }

    [Fact]
    public async Task SetActive_TogglesTourAvailability()
    {
        var tour = TestData.Tour();
        _tours.GetByIdAsync(tour.Id, Arg.Any<CancellationToken>()).Returns(tour);

        var result = await _service.SetActiveAsync(tour.Id, isActive: false);

        result.Value.IsActive.Should().BeFalse();
        await _tours.Received(1).UpdateAsync(tour, Arg.Any<CancellationToken>());
    }
}
