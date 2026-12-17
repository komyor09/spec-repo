using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Admin.Tours;

public sealed class EditModel(TravelAgencyApiClient api) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();

    public Guid? TourId { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool IsNew => TourId is null;

    public async Task<IActionResult> OnGetAsync(Guid? id, CancellationToken ct)
    {
        if (id is null)
        {
            var start = DateTime.Today.AddDays(30);
            Input = new InputModel { StartDate = start, EndDate = start.AddDays(7), AvailableSeats = 20 };
            return Page();
        }

        var tour = await api.GetTourAsync(id.Value, ct);
        if (!tour.IsSuccess)
            return NotFound();

        var t = tour.Value!;
        TourId = t.Id;
        IsActive = t.IsActive;
        Input = new InputModel
        {
            Title = t.Title,
            Destination = t.Destination,
            Description = t.Description,
            ImageUrl = t.ImageUrl,
            Price = (int)Math.Round(t.Price, MidpointRounding.AwayFromZero),
            AvailableSeats = t.AvailableSeats,
            StartDate = t.StartDate.Date,
            EndDate = t.EndDate.Date
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid? id, CancellationToken ct)
    {
        TourId = id;
        if (Input.EndDate <= Input.StartDate)
            ModelState.AddModelError("Input.EndDate", "Дата окончания должна быть позже даты начала.");

        if (!ModelState.IsValid)
            return Page();

        var request = new TourUpsertRequest(
            Input.Title.Trim(),
            Input.Destination.Trim(),
            Input.Price!.Value,
            Input.AvailableSeats!.Value,
            DateTime.SpecifyKind(Input.StartDate!.Value.Date, DateTimeKind.Utc),
            DateTime.SpecifyKind(Input.EndDate!.Value.Date, DateTimeKind.Utc),
            string.IsNullOrWhiteSpace(Input.Description) ? null : Input.Description.Trim(),
            string.IsNullOrWhiteSpace(Input.ImageUrl) ? null : Input.ImageUrl.Trim());

        var result = id is null
            ? await api.CreateTourAsync(request, ct)
            : await api.UpdateTourAsync(id.Value, request, ct);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return Page();
        }

        TempData["Success"] = id is null
            ? $"Тур «{result.Value!.Title}» создан и опубликован."
            : $"Изменения в туре «{result.Value!.Title}» сохранены.";
        return RedirectToPage("/Admin/Tours/Index");
    }

    public sealed class InputModel
    {
        [Required(ErrorMessage = "Укажите название")]
        [StringLength(200, ErrorMessage = "Не длиннее 200 символов")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите направление")]
        [StringLength(100, ErrorMessage = "Не длиннее 100 символов")]
        public string Destination { get; set; } = string.Empty;

        [StringLength(4000, ErrorMessage = "Не длиннее 4000 символов")]
        public string? Description { get; set; }

        [Url(ErrorMessage = "Укажите полный адрес (https://...)")]
        [StringLength(500)]
        public string? ImageUrl { get; set; }

        // Цена в целых долларах: поле формы не зависит от десятичного разделителя локали.
        [Required(ErrorMessage = "Укажите цену")]
        [Range(1, 1_000_000, ErrorMessage = "Цена от $1 до $1 000 000")]
        public int? Price { get; set; }

        [Required(ErrorMessage = "Укажите количество мест")]
        [Range(0, 10_000, ErrorMessage = "От 0 до 10 000")]
        public int? AvailableSeats { get; set; }

        [Required(ErrorMessage = "Укажите дату начала")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "Укажите дату окончания")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }
    }
}
