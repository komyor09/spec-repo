using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Infrastructure;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Account;

public sealed class LoginModel(TravelAgencyApiClient api, IConfiguration configuration, IWebHostEnvironment environment) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }
    [BindProperty(SupportsGet = true)] public bool Expired { get; set; }

    public IReadOnlyList<DemoAccount> DemoAccounts { get; private set; } = [];

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
            return LocalRedirect(SafeReturnUrl);

        LoadDemoAccounts();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        LoadDemoAccounts();
        if (!ModelState.IsValid)
            return Page();

        var result = await api.LoginAsync(Input.Email, Input.Password, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return Page();
        }

        await AuthSession.SignInAsync(HttpContext, result.Value!, Input.RememberMe);
        TempData["Success"] = $"С возвращением, {result.Value!.FullName}!";
        return LocalRedirect(SafeReturnUrl);
    }

    private string SafeReturnUrl => !string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/";

    private void LoadDemoAccounts()
    {
        // Подсказки с демо-учётками показываются только при локальной разработке.
        if (environment.IsDevelopment())
            DemoAccounts = configuration.GetSection("DemoAccounts").Get<List<DemoAccount>>() ?? [];
    }

    public sealed class InputModel
    {
        [Required(ErrorMessage = "Введите Email")]
        [EmailAddress(ErrorMessage = "Некорректный Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите пароль")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = true;
    }

    public sealed record DemoAccount(string Role, string Email, string Password);
}
