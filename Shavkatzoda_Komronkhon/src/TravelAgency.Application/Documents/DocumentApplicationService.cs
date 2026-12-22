using System.Security.Cryptography;
using TravelAgency.Application.Common;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Common;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.Application.Documents;

public sealed record DocumentMetadataResponse(
    Guid Id,
    Guid? BookingId,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string Category,
    string Sha256Checksum,
    DateTime UploadedAtUtc);

public sealed record FileDownloadResult(Stream Stream, string FileName, string ContentType);

public sealed record UploadDocumentCommand(
    Guid BookingId,
    Stream Content,
    long Length,
    string FileName,
    string ContentType,
    string? Category);

/// <summary>
/// Docubinet — архив документов по броням: ваучеры, договоры, сканы паспортов, билеты.
/// </summary>
public interface IDocumentApplicationService
{
    Task<Result<DocumentMetadataResponse>> GenerateBookingVoucherAsync(Guid bookingId, CancellationToken ct = default);
    Task<Result<DocumentMetadataResponse>> GenerateBookingVoucherAsync(Guid bookingId, RequestingUser user, CancellationToken ct = default);
    Task<Result<DocumentMetadataResponse>> UploadDocumentAsync(UploadDocumentCommand command, RequestingUser user, CancellationToken ct = default);
    Task<Result<FileDownloadResult>> DownloadDocumentAsync(Guid documentId, RequestingUser user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DocumentMetadataResponse>>> GetBookingDocumentsAsync(Guid bookingId, RequestingUser user, CancellationToken ct = default);
}

public sealed class DocumentApplicationService(
    IBookingRepository bookingRepository,
    IDocumentRepository documentRepository,
    IFileStorageService fileStorage,
    IVoucherPdfGenerator pdfGenerator,
    TimeProvider timeProvider) : IDocumentApplicationService
{
    public const long MaxUploadSizeBytes = 10 * 1024 * 1024;

    private static readonly Dictionary<string, string[]> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["application/pdf"] = [".pdf"],
        ["image/jpeg"] = [".jpg", ".jpeg"],
        ["image/png"] = [".png"]
    };

    public async Task<Result<DocumentMetadataResponse>> GenerateBookingVoucherAsync(Guid bookingId, CancellationToken ct = default)
    {
        var booking = await bookingRepository.GetByIdAsync(bookingId, ct);
        if (booking?.Tour is null)
            return BookingNotFound(bookingId);

        return await GenerateVoucherAsync(booking, booking.Tour, ct);
    }

    public async Task<Result<DocumentMetadataResponse>> GenerateBookingVoucherAsync(
        Guid bookingId,
        RequestingUser user,
        CancellationToken ct = default)
    {
        var booking = await GetAccessibleBookingAsync(bookingId, user, ct);
        if (booking.IsFailure)
            return booking.Error;

        if (booking.Value.Status == BookingStatus.Cancelled)
            return Error.Conflict("Document.BookingCancelled", "Нельзя сформировать ваучер для отменённой брони.");

        if (booking.Value.Tour is null)
            return BookingNotFound(bookingId);

        return await GenerateVoucherAsync(booking.Value, booking.Value.Tour, ct);
    }

    public async Task<Result<DocumentMetadataResponse>> UploadDocumentAsync(
        UploadDocumentCommand command,
        RequestingUser user,
        CancellationToken ct = default)
    {
        var booking = await GetAccessibleBookingAsync(command.BookingId, user, ct);
        if (booking.IsFailure)
            return booking.Error;

        if (command.Length <= 0)
            return Error.Validation("Document.Empty", "Файл не выбран или пуст.");

        if (command.Length > MaxUploadSizeBytes)
            return Error.Validation("Document.TooLarge", $"Размер файла не должен превышать {MaxUploadSizeBytes / 1024 / 1024} МБ.");

        var safeFileName = SanitizeFileName(command.FileName);
        var extension = Path.GetExtension(safeFileName);
        if (!AllowedContentTypes.TryGetValue(command.ContentType ?? string.Empty, out var extensions)
            || !extensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            return Error.Validation("Document.UnsupportedType", "Допустимы только файлы PDF, JPG и PNG.");
        }

        var category = DocumentCategory.PassportScan;
        if (!string.IsNullOrWhiteSpace(command.Category)
            && (!Enum.TryParse(command.Category, ignoreCase: true, out category) || !Enum.IsDefined(category)))
        {
            return Error.Validation("Document.InvalidCategory", "Неизвестная категория документа.");
        }

        if (category == DocumentCategory.BookingVoucher)
            return Error.Validation("Document.InvalidCategory", "Ваучеры формируются системой автоматически и не загружаются вручную.");

        await using var buffer = new MemoryStream();
        await command.Content.CopyToAsync(buffer, ct);
        if (buffer.Length > MaxUploadSizeBytes)
            return Error.Validation("Document.TooLarge", $"Размер файла не должен превышать {MaxUploadSizeBytes / 1024 / 1024} МБ.");

        var bytes = buffer.ToArray();
        if (!HasExpectedSignature(bytes, command.ContentType!))
            return Error.Validation("Document.UnsupportedType", "Содержимое файла не соответствует его типу.");

        var storageKey = $"uploads/{category.ToString().ToLowerInvariant()}/{UtcNow:yyyy/MM}/{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var document = new StoredDocument(
            command.BookingId,
            safeFileName,
            command.ContentType!.ToLowerInvariant(),
            bytes.LongLength,
            storageKey,
            Convert.ToHexStringLower(SHA256.HashData(bytes)),
            category);

        return await StoreAsync(document, bytes, ct);
    }

    public async Task<Result<FileDownloadResult>> DownloadDocumentAsync(
        Guid documentId,
        RequestingUser user,
        CancellationToken ct = default)
    {
        var doc = await documentRepository.GetByIdAsync(documentId, ct);
        if (doc is null)
            return DocumentNotFound(documentId);

        if (!user.IsStaff)
        {
            if (doc.BookingId is null)
                return DocumentNotFound(documentId);

            var booking = await GetAccessibleBookingAsync(doc.BookingId.Value, user, ct);
            if (booking.IsFailure)
                return DocumentNotFound(documentId);
        }

        var stream = await fileStorage.DownloadAsync(doc.StorageKey, ct);
        if (stream is null)
            return Error.NotFound("Document.FileMissing", "Файл документа отсутствует в хранилище.");

        return new FileDownloadResult(stream, doc.FileName, doc.ContentType);
    }

    public async Task<Result<IReadOnlyList<DocumentMetadataResponse>>> GetBookingDocumentsAsync(
        Guid bookingId,
        RequestingUser user,
        CancellationToken ct = default)
    {
        var booking = await GetAccessibleBookingAsync(bookingId, user, ct);
        if (booking.IsFailure)
            return booking.Error;

        var docs = await documentRepository.GetByBookingIdAsync(bookingId, ct);
        return Result.Success<IReadOnlyList<DocumentMetadataResponse>>(docs.Select(ToResponse).ToList());
    }

    private async Task<Result<DocumentMetadataResponse>> GenerateVoucherAsync(Booking booking, Tour tour, CancellationToken ct)
    {
        var pdfBytes = pdfGenerator.GenerateVoucherPdf(booking, tour);
        var fileName = $"TourVoucher_{booking.Id.ToString()[..8].ToUpperInvariant()}.pdf";
        var storageKey = $"vouchers/{UtcNow:yyyy/MM}/{Guid.NewGuid():N}_{fileName}";

        var document = new StoredDocument(
            booking.Id,
            fileName,
            "application/pdf",
            pdfBytes.LongLength,
            storageKey,
            Convert.ToHexStringLower(SHA256.HashData(pdfBytes)),
            DocumentCategory.BookingVoucher);

        return await StoreAsync(document, pdfBytes, ct);
    }

    private async Task<Result<DocumentMetadataResponse>> StoreAsync(StoredDocument document, byte[] content, CancellationToken ct)
    {
        using (var stream = new MemoryStream(content, writable: false))
        {
            await fileStorage.UploadAsync(stream, document.StorageKey, document.ContentType, ct);
        }

        try
        {
            await documentRepository.AddAsync(document, ct);
            await documentRepository.SaveChangesAsync(ct);
        }
        catch
        {
            // Не оставляем «осиротевший» файл, если метаданные не удалось сохранить.
            await fileStorage.DeleteAsync(document.StorageKey, CancellationToken.None);
            throw;
        }

        return ToResponse(document);
    }

    private async Task<Result<Booking>> GetAccessibleBookingAsync(Guid bookingId, RequestingUser user, CancellationToken ct)
    {
        var booking = await bookingRepository.GetByIdAsync(bookingId, ct);
        if (booking is null || (!user.IsStaff && !booking.BelongsTo(user.Id, user.Email)))
            return BookingNotFound(bookingId);

        return booking;
    }

    private static string SanitizeFileName(string? fileName)
    {
        var name = Path.GetFileName(fileName ?? string.Empty);
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(name.Select(c => invalid.Contains(c) || char.IsControl(c) ? '_' : c).ToArray()).Trim();
        if (cleaned.Length > 200)
            cleaned = cleaned[^200..];
        return string.IsNullOrWhiteSpace(cleaned) ? "document" : cleaned;
    }

    private static bool HasExpectedSignature(byte[] bytes, string contentType) => contentType.ToLowerInvariant() switch
    {
        "application/pdf" => bytes.AsSpan().StartsWith("%PDF"u8),
        "image/png" => bytes.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 }),
        "image/jpeg" => bytes.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }),
        _ => false
    };

    private DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;

    private static Error BookingNotFound(Guid id) => Error.NotFound("Booking.NotFound", $"Бронь с ID '{id}' не найдена.");

    private static Error DocumentNotFound(Guid id) => Error.NotFound("Document.NotFound", $"Документ с ID '{id}' не найден.");

    private static DocumentMetadataResponse ToResponse(StoredDocument d) =>
        new(d.Id, d.BookingId, d.FileName, d.ContentType, d.SizeInBytes, d.Category.ToString(), d.Sha256Checksum, d.UploadedAtUtc);
}
