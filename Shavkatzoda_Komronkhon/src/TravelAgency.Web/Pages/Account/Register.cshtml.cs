using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Infrastructure;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Account;

public sealed class RegisterModel(TravelAgencyApiClient api) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    public IActionResult OnGet() =>
        User.Identity?.IsAuthenticated == true ? LocalRedirect("/") : Page();

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await api.RegisterAsync(Input.FullName, Input.Email, Input.Password, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return Page();
        }

        await AuthSession.SignInAsync(HttpContext, result.Value!, isPersistent: true);
        TempData["Success"] = "Аккаунт создан. Добро пожаловать в Safar!";
        return LocalRedirect(!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/Tours");
    }

    public sealed class InputModel
    {
        [Required(ErrorMessage = "Как к вам обращаться?")]
        [StringLength(150, ErrorMessage = "Не длиннее 150 символов")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите Email")]
        [EmailAddress(ErrorMessage = "Некорректный Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Придумайте пароль")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "Пароль — от 8 символов")]
        [RegularExpression(@"^(?=.*[A-Za-zА-Яа-яЁё])(?=.*\d).+$", ErrorMessage = "Пароль должен содержать букву и цифру")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
