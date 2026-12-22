using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Account;

public sealed class LogoutModel(TravelAgencyApiClient api) : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/Index");

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            try
            {
                // Отзываем refresh-токен на стороне API, чтобы сессию нельзя было продолжить.
                await api.LogoutAsync(ct);
            }
            catch (ApiUnauthorizedException)
            {
                // Токен уже недействителен — достаточно удалить cookie.
            }
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("/Index");
    }
}
