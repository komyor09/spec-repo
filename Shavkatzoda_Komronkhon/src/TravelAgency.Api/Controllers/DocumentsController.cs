using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelAgency.Application.Documents;

namespace TravelAgency.Api.Controllers;

[ApiVersion(1.0)]
[Authorize]
public sealed class DocumentsController(IDocumentApplicationService documentService) : ApiControllerBase
{
    private const long MaxRequestSize = DocumentApplicationService.MaxUploadSizeBytes + 64 * 1024;

    [HttpPost("bookings/{bookingId:guid}/generate-voucher")]
    [ProducesResponseType<DocumentMetadataResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GenerateVoucher(Guid bookingId, CancellationToken ct) =>
        FromResult(await documentService.GenerateBookingVoucherAsync(bookingId, CurrentUser, ct));

    /// <summary>Загрузка документа (PDF/JPG/PNG до 10 МБ) к брони.</summary>
    [HttpPost("bookings/{bookingId:guid}/upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxRequestSize)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestSize)]
    [ProducesResponseType<DocumentMetadataResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Upload(
        Guid bookingId,
        IFormFile? file,
        [FromQuery] string? category,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return Problem(Domain.Common.Error.Validation("Document.Empty", "Файл не выбран или пуст."));

        await using var stream = file.OpenReadStream();
        var command = new UploadDocumentCommand(bookingId, stream, file.Length, file.FileName, file.ContentType, category);
        return FromResult(await documentService.UploadDocumentAsync(command, CurrentUser, ct));
    }

    [HttpGet("{documentId:guid}/download")]
    [Produces("application/octet-stream", "application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid documentId, CancellationToken ct)
    {
        var result = await documentService.DownloadDocumentAsync(documentId, CurrentUser, ct);
        if (result.IsFailure)
            return Problem(result.Error);

        return File(result.Value.Stream, result.Value.ContentType, result.Value.FileName, enableRangeProcessing: true);
    }

    [HttpGet("bookings/{bookingId:guid}")]
    [ProducesResponseType<IReadOnlyList<DocumentMetadataResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByBooking(Guid bookingId, CancellationToken ct) =>
        FromResult(await documentService.GetBookingDocumentsAsync(bookingId, CurrentUser, ct));
}
