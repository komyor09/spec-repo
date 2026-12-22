using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Admin;

public sealed class UsersModel(TravelAgencyApiClient api) : PageModel
{
    public static readonly IReadOnlyList<string> Roles = ["Customer", "Agent", "Admin"];

    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    [BindProperty(SupportsGet = true, Name = "p")] public int PageNumber { get; set; } = 1;

    public PagedResult<UserDto> Result { get; private set; } = PagedResult<UserDto>.Empty;
    public string? LoadError { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        var result = await api.SearchUsersAsync(Q, Math.Max(1, PageNumber), ct);
        if (result.IsSuccess)
            Result = result.Value!;
        else
            LoadError = result.Error;
    }

    public async Task<IActionResult> OnPostRoleAsync(Guid id, string role, CancellationToken ct)
    {
        var result = await api.ChangeUserRoleAsync(id, role, ct);
        TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess
            ? $"{result.Value!.FullName}: роль изменена на «{TravelAgency.Web.Infrastructure.Display.Role(result.Value.Role)}»."
            : result.Error;
        return RedirectToPage(new { q = Q, p = PageNumber });
    }
}
