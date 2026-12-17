using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Bookings;

public sealed class IndexModel(TravelAgencyApiClient api) : PageModel
{
    public IReadOnlyList<BookingDto> Upcoming { get; private set; } = [];
    public IReadOnlyList<BookingDto> Past { get; private set; } = [];
    public IReadOnlyList<BookingDto> Cancelled { get; private set; } = [];
    public string? LoadError { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        var result = await api.GetMyBookingsAsync(ct);
        if (!result.IsSuccess)
        {
            LoadError = result.Error;
            return;
        }

        var now = DateTime.UtcNow;
        var bookings = result.Value!;
        Cancelled = bookings.Where(b => b.Status == "Cancelled").OrderByDescending(b => b.CancelledAtUtc).ToList();
        var active = bookings.Where(b => b.Status != "Cancelled").ToList();
        Upcoming = active.Where(b => b.TourEndDate is null || b.TourEndDate >= now).OrderBy(b => b.TourStartDate).ToList();
        Past = active.Where(b => b.TourEndDate < now).OrderByDescending(b => b.TourStartDate).ToList();
    }
}
