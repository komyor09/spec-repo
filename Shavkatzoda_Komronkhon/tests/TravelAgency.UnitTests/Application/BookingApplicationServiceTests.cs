using Microsoft.Extensions.Logging.Abstractions;
using TravelAgency.Application.Bookings;
using TravelAgency.Application.Common;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.UnitTests.Application;

public class BookingApplicationServiceTests
{
    private readonly ITourRepository _tours = Substitute.For<ITourRepository>();
    private readonly IBookingRepository _bookings = Substitute.For<IBookingRepository>();
    private readonly IEventBus _eventBus = Substitute.For<IEventBus>();
    private readonly BookingApplicationService _service;

    public BookingApplicationServiceTests()
    {
        _service = new BookingApplicationService(
            _tours,
            _bookings,
            TestData.Metrics(),
            _eventBus,
            TestData.Clock(),
            NullLogger<BookingApplicationService>.Instance);
    }

    [Fact]
    public async Task CreateBooking_WhenTourNotFound_ReturnsNotFound()
    {
        var request = new CreateBookingRequest(Guid.NewGuid(), "Komronkhon", null, 2);

        var result = await _service.CreateBookingAsync(request, TestData.Customer());

        result.Error.Code.Should().Be("Tour.NotFound");
        await _bookings.DidNotReceiveWithAnyArgs().AddAsync(default!);
    }

    [Fact]
    public async Task CreateBooking_WithAvailableSeats_SavesBookingAndPublishesEvent()
    {
        var tour = TestData.Tour(price: 1000m, seats: 10);
        _tours.GetByIdAsync(tour.Id, Arg.Any<CancellationToken>()).Returns(tour);
        var customer = TestData.Customer();

        var result = await _service.CreateBookingAsync(new CreateBookingRequest(tour.Id, "Komronkhon", null, 2), customer);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalPrice.Should().Be(2000m);
        result.Value.Status.Should().Be("Pending");
        tour.AvailableSeats.Should().Be(8);

        await _bookings.Received(1).AddAsync(
            Arg.Is<Booking>(b => b.TourId == tour.Id && b.UserId == customer.Id && b.CustomerEmail == customer.Email),
            Arg.Any<CancellationToken>());
        await _tours.Received(1).UpdateAsync(tour, Arg.Any<CancellationToken>());
        await _eventBus.Received(1).PublishAsync(
            Arg.Is<BookingCreatedEvent>(e => e.TourId == tour.Id),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateBooking_ByCustomer_IgnoresForeignEmailFromRequest()
    {
        var tour = TestData.Tour();
        _tours.GetByIdAsync(tour.Id, Arg.Any<CancellationToken>()).Returns(tour);
        var customer = TestData.Customer("me@example.com");

        var result = await _service.CreateBookingAsync(new CreateBookingRequest(tour.Id, "Me", "victim@example.com", 1), customer);

        result.Value.CustomerEmail.Should().Be("me@example.com");
    }

    [Fact]
    public async Task CreateBooking_ByAgent_ForAnotherCustomer_UsesRequestEmailWithoutOwner()
    {
        var tour = TestData.Tour();
        _tours.GetByIdAsync(tour.Id, Arg.Any<CancellationToken>()).Returns(tour);

        var result = await _service.CreateBookingAsync(new CreateBookingRequest(tour.Id, "Клиент", "Client@Example.com", 1), TestData.Agent());

        result.Value.CustomerEmail.Should().Be("client@example.com");
        await _bookings.Received(1).AddAsync(Arg.Is<Booking>(b => b.UserId == null), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateBooking_WhenNotEnoughSeats_ReturnsConflict()
    {
        var tour = TestData.Tour(seats: 1);
        _tours.GetByIdAsync(tour.Id, Arg.Any<CancellationToken>()).Returns(tour);

        var result = await _service.CreateBookingAsync(new CreateBookingRequest(tour.Id, "Komronkhon", null, 2), TestData.Customer());

        result.Error.Code.Should().Be("Tour.NotEnoughSeats");
        await _tours.DidNotReceiveWithAnyArgs().UpdateAsync(default!);
    }

    [Fact]
    public async Task CreateBooking_OnConcurrencyConflict_ReturnsConflictAndDoesNotPublish()
    {
        var tour = TestData.Tour();
        _tours.GetByIdAsync(tour.Id, Arg.Any<CancellationToken>()).Returns(tour);
        _tours.UpdateAsync(tour, Arg.Any<CancellationToken>()).Returns<Task>(_ => throw new ConcurrencyConflictException("conflict"));

        var result = await _service.CreateBookingAsync(new CreateBookingRequest(tour.Id, "Komronkhon", null, 1), TestData.Customer());

        result.Error.Code.Should().Be("Booking.ConcurrencyConflict");
        await _eventBus.DidNotReceiveWithAnyArgs().PublishAsync<BookingCreatedEvent>(default!);
    }

    [Fact]
    public async Task CreateBooking_WhenEventBusFails_StillReturnsSuccess()
    {
        var tour = TestData.Tour();
        _tours.GetByIdAsync(tour.Id, Arg.Any<CancellationToken>()).Returns(tour);
        _eventBus.PublishAsync(Arg.Any<BookingCreatedEvent>(), Arg.Any<CancellationToken>())
            .Returns<Task>(_ => throw new TimeoutException("broker is down"));

        var result = await _service.CreateBookingAsync(new CreateBookingRequest(tour.Id, "Komronkhon", null, 1), TestData.Customer());

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task GetById_ForeignBookingForCustomer_ReturnsNotFound()
    {
        var tour = TestData.Tour();
        var booking = TestData.Booking(tour, TestData.Customer("owner@example.com"));
        _bookings.GetByIdAsync(booking.Id, Arg.Any<CancellationToken>()).Returns(booking);

        var result = await _service.GetByIdAsync(booking.Id, TestData.Customer("stranger@example.com"));

        result.Error.Code.Should().Be("Booking.NotFound");
    }

    [Fact]
    public async Task GetById_ForeignBookingForAgent_ReturnsBooking()
    {
        var booking = TestData.Booking(TestData.Tour(), TestData.Customer("owner@example.com"));
        _bookings.GetByIdAsync(booking.Id, Arg.Any<CancellationToken>()).Returns(booking);

        var result = await _service.GetByIdAsync(booking.Id, TestData.Agent());

        result.IsSuccess.Should().BeTrue();
        result.Value.TourTitle.Should().Be("Imperial Dubai");
    }

    [Fact]
    public async Task Cancel_OwnBooking_ReleasesSeatsAndPublishesEvent()
    {
        var tour = TestData.Tour(seats: 10);
        var owner = TestData.Customer();
        var booking = TestData.Booking(tour, owner, seats: 3);
        _bookings.GetByIdAsync(booking.Id, Arg.Any<CancellationToken>()).Returns(booking);

        var result = await _service.CancelAsync(booking.Id, owner);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("Cancelled");
        tour.AvailableSeats.Should().Be(10);
        await _tours.Received(1).UpdateAsync(tour, Arg.Any<CancellationToken>());
        await _eventBus.Received(1).PublishAsync(Arg.Any<BookingCancelledEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Cancel_ForeignBooking_ReturnsNotFoundAndKeepsBooking()
    {
        var tour = TestData.Tour();
        var booking = TestData.Booking(tour, TestData.Customer("owner@example.com"));
        _bookings.GetByIdAsync(booking.Id, Arg.Any<CancellationToken>()).Returns(booking);

        var result = await _service.CancelAsync(booking.Id, TestData.Customer("stranger@example.com"));

        result.Error.Code.Should().Be("Booking.NotFound");
        booking.Status.Should().Be(BookingStatus.Pending);
    }

    [Fact]
    public async Task Confirm_PendingBooking_SavesChanges()
    {
        var booking = TestData.Booking(TestData.Tour(), TestData.Customer());
        _bookings.GetByIdAsync(booking.Id, Arg.Any<CancellationToken>()).Returns(booking);

        var result = await _service.ConfirmAsync(booking.Id);

        result.Value.Status.Should().Be("Confirmed");
        await _bookings.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Search_NormalizesPaging()
    {
        _bookings.SearchAsync(Arg.Any<BookingSearchCriteria>(), Arg.Any<CancellationToken>())
            .Returns(PagedResult<Booking>.Empty(1, 100));

        await _service.SearchAsync(new BookingQuery { Page = -5, PageSize = 1000, Search = "  ivan " });

        await _bookings.Received(1).SearchAsync(
            Arg.Is<BookingSearchCriteria>(c => c.Page == 1 && c.PageSize == Paging.MaxPageSize && c.Search == "ivan"),
            Arg.Any<CancellationToken>());
    }
}
