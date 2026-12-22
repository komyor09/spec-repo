using System.Diagnostics.Metrics;
using Microsoft.Extensions.Time.Testing;
using TravelAgency.Application.Common;
using TravelAgency.Application.Common.Diagnostics;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.UnitTests;

internal static class TestData
{
    public static readonly DateTime Now = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    public static FakeTimeProvider Clock() => new(new DateTimeOffset(Now));

    public static Tour Tour(
        decimal price = 1000m,
        int seats = 10,
        int startsInDays = 10,
        int nights = 7,
        string title = "Imperial Dubai",
        string destination = "ОАЭ") =>
        global::TravelAgency.Domain.Entities.Tour.Create(
            title,
            destination,
            price,
            seats,
            Now.AddDays(startsInDays),
            Now.AddDays(startsInDays + nights),
            "Описание тура",
            "https://example.com/tour.jpg").Value;

    public static RequestingUser Customer(string email = "koma@example.com") =>
        new(Guid.NewGuid(), email, "Komronkhon", UserRole.Customer);

    public static RequestingUser Agent() =>
        new(Guid.NewGuid(), "agent@example.com", "Agent Smith", UserRole.Agent);

    public static RequestingUser Admin() =>
        new(Guid.NewGuid(), "admin@example.com", "Admin", UserRole.Admin);

    public static Booking Booking(Tour tour, RequestingUser owner, int seats = 2) =>
        global::TravelAgency.Domain.Entities.Booking.Create(tour, owner.Id, owner.FullName, owner.Email, seats, Now).Value;

    public static TravelAgencyMetrics Metrics()
    {
        var meterFactory = Substitute.For<IMeterFactory>();
        meterFactory.Create(Arg.Any<MeterOptions>()).Returns(new Meter("TravelAgency.Tests"));
        return new TravelAgencyMetrics(meterFactory);
    }
}
