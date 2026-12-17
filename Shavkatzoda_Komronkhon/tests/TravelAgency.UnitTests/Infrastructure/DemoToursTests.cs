using TravelAgency.Domain.Entities;
using TravelAgency.Infrastructure.Persistence.Seeding;

namespace TravelAgency.UnitTests.Infrastructure;

public class DemoToursTests
{
    [Fact]
    public void Create_AllDemoToursPassDomainValidation()
    {
        // Tour.Create(...).Value бросает исключение при ошибке валидации, поэтому достаточно материализовать список.
        var tours = DemoTours.Create(TestData.Now).ToList();

        tours.Should().HaveCount(14);
        tours.Select(t => t.Title).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Create_EveryTourHasCoverProgramAndGallery()
    {
        foreach (var tour in DemoTours.Create(TestData.Now))
        {
            tour.ImageUrl.Should().StartWith("https://", because: tour.Title);
            tour.Description.Length.Should().BeLessThanOrEqualTo(Tour.DescriptionMaxLength, because: tour.Title);
            tour.Description.Should().Contain("## Программа").And.Contain("## Галерея", because: tour.Title);
        }
    }
}
