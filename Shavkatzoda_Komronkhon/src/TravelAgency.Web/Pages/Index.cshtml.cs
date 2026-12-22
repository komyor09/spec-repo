using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages;

public sealed class IndexModel(TravelAgencyApiClient api) : PageModel
{
    public IReadOnlyList<TourDto> Popular { get; private set; } = [];
    public IReadOnlyList<TourDto> Upcoming { get; private set; } = [];
    public IReadOnlyList<string> Destinations { get; private set; } = [];
    public int TotalTours { get; private set; }
    public string? Error { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        var popularTask = api.SearchToursAsync(new TourSearchQuery { SortBy = "Rating", PageSize = 6 }, ct);
        var upcomingTask = api.SearchToursAsync(new TourSearchQuery { SortBy = "StartDate", PageSize = 4 }, ct);
        var destinationsTask = api.GetDestinationsAsync(ct);
        await Task.WhenAll(popularTask, upcomingTask, destinationsTask);

        var popular = await popularTask;
        if (!popular.IsSuccess)
        {
            Error = popular.Error;
            return;
        }

        Popular = popular.Value!.Items;
        TotalTours = popular.Value.TotalCount;
        Upcoming = (await upcomingTask).Value?.Items ?? [];
        Destinations = (await destinationsTask).Value ?? [];
    }
}
