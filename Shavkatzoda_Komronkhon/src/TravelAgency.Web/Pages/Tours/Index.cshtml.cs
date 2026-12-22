using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Tours;

public sealed class IndexModel(TravelAgencyApiClient api) : PageModel
{
    public static readonly (string Value, string Text)[] SortOptions =
    [
        ("StartDate", "Сначала ближайшие"),
        ("PriceAsc", "Сначала дешевле"),
        ("PriceDesc", "Сначала дороже"),
        ("Rating", "По рейтингу")
    ];

    [BindProperty(SupportsGet = true, Name = "q")] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public string? Destination { get; set; }
    [BindProperty(SupportsGet = true)] public int? MinPrice { get; set; }
    [BindProperty(SupportsGet = true)] public int? MaxPrice { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? From { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? To { get; set; }
    [BindProperty(SupportsGet = true)] public int? Guests { get; set; }
    [BindProperty(SupportsGet = true)] public string? SortBy { get; set; }
    [BindProperty(SupportsGet = true, Name = "p")] public int PageNumber { get; set; } = 1;

    public PagedResult<TourDto> Result { get; private set; } = PagedResult<TourDto>.Empty;
    public IReadOnlyList<string> Destinations { get; private set; } = [];
    public string? Error { get; private set; }

    public bool HasFilters =>
        !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrWhiteSpace(Destination) || MinPrice.HasValue
        || MaxPrice.HasValue || From.HasValue || To.HasValue || Guests is > 1;

    public async Task OnGetAsync(CancellationToken ct)
    {
        if (!SortOptions.Any(o => o.Value == SortBy))
            SortBy = "StartDate";

        var query = new TourSearchQuery
        {
            Search = Search,
            Destination = Destination,
            MinPrice = MinPrice,
            MaxPrice = MaxPrice,
            StartFrom = From,
            StartTo = To,
            MinSeats = Guests is > 1 ? Guests : null,
            SortBy = SortBy,
            Page = Math.Max(1, PageNumber),
            PageSize = 9
        };

        var resultTask = api.SearchToursAsync(query, ct);
        var destinationsTask = api.GetDestinationsAsync(ct);
        await Task.WhenAll(resultTask, destinationsTask);

        var result = await resultTask;
        if (result.IsSuccess)
            Result = result.Value!;
        else
            Error = result.Error;

        Destinations = (await destinationsTask).Value ?? [];
    }

    public IDictionary<string, string?> RouteValues() => new Dictionary<string, string?>
    {
        ["q"] = Search,
        ["destination"] = Destination,
        ["minPrice"] = MinPrice?.ToString(System.Globalization.CultureInfo.InvariantCulture),
        ["maxPrice"] = MaxPrice?.ToString(System.Globalization.CultureInfo.InvariantCulture),
        ["from"] = From?.ToString("yyyy-MM-dd"),
        ["to"] = To?.ToString("yyyy-MM-dd"),
        ["guests"] = Guests?.ToString(),
        ["sortBy"] = SortBy
    };
}
