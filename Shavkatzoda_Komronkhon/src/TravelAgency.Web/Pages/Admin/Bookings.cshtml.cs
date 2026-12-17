using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Admin;

public sealed class BookingsModel(TravelAgencyApiClient api) : PageModel
{
    public static readonly IReadOnlyList<string> Statuses = ["Pending", "Confirmed", "Cancelled"];

    [BindProperty(SupportsGet = true)] public string? Status { get; set; }
    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    [BindProperty(SupportsGet = true, Name = "p")] public int PageNumber { get; set; } = 1;

    public PagedResult<BookingDto> Result { get; private set; } = PagedResult<BookingDto>.Empty;
    public string? LoadError { get; private set; }

    public Dictionary<string, string?> RouteValues => new() { ["status"] = Status, ["q"] = Q };

    public async Task OnGetAsync(CancellationToken ct)
    {
        if (Status is not null && !Statuses.Contains(Status))
            Status = null;

        var result = await api.SearchBookingsAsync(Status, Q, Math.Max(1, PageNumber), ct);
        if (result.IsSuccess)
            Result = result.Value!;
        else
            LoadError = result.Error;
    }

    public async Task<IActionResult> OnPostConfirmAsync(Guid id, CancellationToken ct)
    {
        var result = await api.ConfirmBookingAsync(id, ct);
        TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess ? $"Бронь {result.Value!.CustomerName} подтверждена." : result.Error;
        return RedirectToPage(new { status = Status, q = Q, p = PageNumber });
    }

    public async Task<IActionResult> OnPostCancelAsync(Guid id, CancellationToken ct)
    {
        var result = await api.CancelBookingAsync(id, ct);
        TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess ? $"Бронь {result.Value!.CustomerName} отменена." : result.Error;
        return RedirectToPage(new { status = Status, q = Q, p = PageNumber });
    }
}
