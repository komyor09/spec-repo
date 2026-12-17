using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Admin.Tours;

public sealed class IndexModel(TravelAgencyApiClient api) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    [BindProperty(SupportsGet = true)] public bool ShowPast { get; set; }
    [BindProperty(SupportsGet = true, Name = "p")] public int PageNumber { get; set; } = 1;

    public PagedResult<TourDto> Result { get; private set; } = PagedResult<TourDto>.Empty;
    public string? LoadError { get; private set; }

    public Dictionary<string, string?> RouteValues => new() { ["q"] = Q, ["showPast"] = ShowPast ? "true" : null };

    public async Task OnGetAsync(CancellationToken ct)
    {
        var result = await api.SearchToursAsync(new TourSearchQuery
        {
            Search = Q,
            IncludeInactive = true,
            IncludePast = ShowPast,
            SortBy = "StartDate",
            Page = Math.Max(1, PageNumber),
            PageSize = 15
        }, ct);

        if (result.IsSuccess)
            Result = result.Value!;
        else
            LoadError = result.Error;
    }

    public async Task<IActionResult> OnPostToggleAsync(Guid id, bool activate, CancellationToken ct)
    {
        var result = await api.SetTourActiveAsync(id, activate, ct);
        TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess
            ? $"Тур «{result.Value!.Title}» {(activate ? "опубликован" : "снят с продажи")}."
            : result.Error;
        return RedirectToPage(new { q = Q, showPast = ShowPast, p = PageNumber });
    }
}
