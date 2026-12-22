using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Admin;

public sealed class IndexModel(TravelAgencyApiClient api) : PageModel
{
    public DashboardDto? Dashboard { get; private set; }
    public IReadOnlyList<BookingDto> PendingBookings { get; private set; } = [];
    public string? LoadError { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        var dashboardTask = api.GetDashboardAsync(ct);
        var pendingTask = api.SearchBookingsAsync("Pending", null, 1, ct);
        await Task.WhenAll(dashboardTask, pendingTask);

        if (!dashboardTask.Result.IsSuccess)
        {
            LoadError = dashboardTask.Result.Error;
            return;
        }

        Dashboard = dashboardTask.Result.Value;
        if (pendingTask.Result.IsSuccess)
            PendingBookings = pendingTask.Result.Value!.Items.Take(6).ToList();
    }
}
