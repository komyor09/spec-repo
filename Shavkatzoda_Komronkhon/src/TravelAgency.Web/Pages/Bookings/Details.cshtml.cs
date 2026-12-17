using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelAgency.Web.Infrastructure;
using TravelAgency.Web.Services;

namespace TravelAgency.Web.Pages.Bookings;

public sealed class DetailsModel(TravelAgencyApiClient api) : PageModel
{
    public static readonly IReadOnlyList<string> UploadCategories = ["PassportScan", "FlightTicket", "Contract"];

    public BookingDto Booking { get; private set; } = null!;
    public IReadOnlyList<DocumentDto> Documents { get; private set; } = [];

    [BindProperty] public IFormFile? Upload { get; set; }
    [BindProperty] public string UploadCategory { get; set; } = "PassportScan";

    public bool IsCancelled => Booking.Status == "Cancelled";
    public bool HasStarted => Booking.TourStartDate is { } start && start <= DateTime.UtcNow;
    public bool CanCancel => !IsCancelled && !HasStarted;
    public bool CanConfirm => Booking.Status == "Pending" && AuthSession.IsStaff(User);
    public bool HasVoucher => Documents.Any(d => d.Category == "BookingVoucher");

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken ct) =>
        await LoadAsync(id, ct) ? Page() : NotFound();

    public async Task<IActionResult> OnPostCancelAsync(Guid id, CancellationToken ct)
    {
        var result = await api.CancelBookingAsync(id, ct);
        SetFlash(result.IsSuccess, "Бронь отменена, места возвращены в продажу.", result.Error);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostConfirmAsync(Guid id, CancellationToken ct)
    {
        var result = await api.ConfirmBookingAsync(id, ct);
        SetFlash(result.IsSuccess, "Бронь подтверждена.", result.Error);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostVoucherAsync(Guid id, CancellationToken ct)
    {
        var result = await api.GenerateVoucherAsync(id, ct);
        SetFlash(result.IsSuccess, "Ваучер сформирован — его можно скачать ниже.", result.Error);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostUploadAsync(Guid id, CancellationToken ct)
    {
        if (Upload is null || Upload.Length == 0)
        {
            TempData["Error"] = "Выберите файл для загрузки.";
            return RedirectToPage(new { id });
        }

        if (!UploadCategories.Contains(UploadCategory))
        {
            TempData["Error"] = "Выберите тип документа.";
            return RedirectToPage(new { id });
        }

        var result = await api.UploadDocumentAsync(id, Upload, UploadCategory, ct);
        SetFlash(result.IsSuccess, $"Документ «{Upload.FileName}» загружен.", result.Error);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnGetDownloadAsync(Guid id, Guid documentId, CancellationToken ct)
    {
        var result = await api.DownloadDocumentAsync(documentId, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToPage(new { id });
        }

        var file = result.Value!;
        Response.RegisterForDispose(file.Content);
        return File(file.Content, file.ContentType, file.FileName);
    }

    private async Task<bool> LoadAsync(Guid id, CancellationToken ct)
    {
        var booking = await api.GetBookingAsync(id, ct);
        if (!booking.IsSuccess)
            return false;

        Booking = booking.Value!;
        var documents = await api.GetBookingDocumentsAsync(id, ct);
        Documents = documents.IsSuccess
            ? documents.Value!.OrderByDescending(d => d.UploadedAtUtc).ToList()
            : [];
        return true;
    }

    private void SetFlash(bool success, string message, string? error) =>
        TempData[success ? "Success" : "Error"] = success ? message : error;
}
