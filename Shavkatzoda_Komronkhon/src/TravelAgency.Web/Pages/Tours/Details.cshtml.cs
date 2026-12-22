using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Infrastructure;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Tours;

public sealed class DetailsModel(TravelAgencyApiClient api) : PageModel
{
    public TourDto Tour { get; private set; } = default!;
    public PagedResult<ReviewDto> Reviews { get; private set; } = PagedResult<ReviewDto>.Empty;
    public ReviewEligibilityDto? Eligibility { get; private set; }

    [BindProperty(SupportsGet = true, Name = "rp")] public int ReviewsPage { get; set; } = 1;

    [BindProperty] public BookingInput Booking { get; set; } = new();
    [BindProperty] public ReviewInput Review { get; set; } = new();

    public bool CanBook => Tour.IsActive && Tour.AvailableSeats > 0 && Tour.StartDate > DateTime.UtcNow;

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken ct)
    {
        if (!await LoadAsync(id, ct))
            return NotFound();

        Booking.CustomerName = User.Identity?.IsAuthenticated == true ? User.DisplayName() : string.Empty;
        return Page();
    }

    public async Task<IActionResult> OnPostBookAsync(Guid id, CancellationToken ct)
    {
        if (User.Identity?.IsAuthenticated != true)
            return Challenge();

        ModelState.Remove("Review.Rating");
        if (!ModelState.IsValid)
        {
            await LoadAsync(id, ct);
            return Page();
        }

        var result = await api.CreateBookingAsync(
            new CreateBookingRequest(id, Booking.CustomerName, User.IsStaff() ? Booking.CustomerEmail : null, Booking.Seats),
            ct);

        if (!result.IsSuccess)
        {
            ViewData["Error"] = result.Error;
            await LoadAsync(id, ct);
            return Page();
        }

        TempData["Success"] = "Бронь создана! Мы уже готовим ваш ваучер — он появится в документах через несколько секунд.";
        return RedirectToPage("/Bookings/Details", new { id = result.Value!.Id });
    }

    public async Task<IActionResult> OnPostReviewAsync(Guid id, CancellationToken ct)
    {
        if (User.Identity?.IsAuthenticated != true)
            return Challenge();

        var result = await api.AddReviewAsync(id, Review.Rating, Review.Comment, ct);
        if (result.IsSuccess)
            TempData["Success"] = "Спасибо! Ваш отзыв опубликован.";
        else
            TempData["Error"] = result.Error;

        return Redirect($"/Tours/Details/{id}#reviews");
    }

    private async Task<bool> LoadAsync(Guid id, CancellationToken ct)
    {
        var tourResult = await api.GetTourAsync(id, ct);
        if (!tourResult.IsSuccess)
            return false;

        Tour = tourResult.Value!;
        var reviewsTask = api.GetReviewsAsync(id, Math.Max(1, ReviewsPage), ct);
        var eligibilityTask = User.Identity?.IsAuthenticated == true
            ? api.GetReviewEligibilityAsync(id, ct)
            : Task.FromResult(ApiResult<ReviewEligibilityDto>.Success(new ReviewEligibilityDto(false, null)));
        await Task.WhenAll(reviewsTask, eligibilityTask);

        Reviews = (await reviewsTask).Value ?? PagedResult<ReviewDto>.Empty;
        Eligibility = (await eligibilityTask).Value;
        return true;
    }

    public sealed class BookingInput
    {
        [Required(ErrorMessage = "Укажите имя туриста")]
        [StringLength(150, ErrorMessage = "Не длиннее 150 символов")]
        public string CustomerName { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Некорректный Email")]
        public string? CustomerEmail { get; set; }

        [Range(1, 20, ErrorMessage = "От 1 до 20 мест")]
        public int Seats { get; set; } = 2;
    }

    public sealed class ReviewInput
    {
        [Range(1, 5, ErrorMessage = "Поставьте оценку от 1 до 5")]
        public int Rating { get; set; } = 5;

        [StringLength(1000)]
        public string? Comment { get; set; }
    }
}
