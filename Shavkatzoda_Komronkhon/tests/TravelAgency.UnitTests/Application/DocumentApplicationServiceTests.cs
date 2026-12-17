using System.Text;
using TravelAgency.Application.Documents;
using TravelAgency.Application.Interfaces;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Enums;

namespace TravelAgency.UnitTests.Application;

public class DocumentApplicationServiceTests
{
    private readonly IBookingRepository _bookings = Substitute.For<IBookingRepository>();
    private readonly IDocumentRepository _documents = Substitute.For<IDocumentRepository>();
    private readonly IFileStorageService _storage = Substitute.For<IFileStorageService>();
    private readonly IVoucherPdfGenerator _pdf = Substitute.For<IVoucherPdfGenerator>();
    private readonly DocumentApplicationService _service;

    public DocumentApplicationServiceTests()
    {
        _pdf.GenerateVoucherPdf(Arg.Any<Booking>(), Arg.Any<Tour>()).Returns(Encoding.ASCII.GetBytes("%PDF-1.7 voucher"));
        _service = new DocumentApplicationService(_bookings, _documents, _storage, _pdf, TestData.Clock());
    }

    private Booking ArrangeBooking(out global::TravelAgency.Application.Common.RequestingUser owner)
    {
        owner = TestData.Customer();
        var booking = TestData.Booking(TestData.Tour(), owner);
        _bookings.GetByIdAsync(booking.Id, Arg.Any<CancellationToken>()).Returns(booking);
        return booking;
    }

    private static UploadDocumentCommand Upload(Guid bookingId, byte[] content, string fileName, string contentType, string? category = null) =>
        new(bookingId, new MemoryStream(content), content.Length, fileName, contentType, category);

    [Fact]
    public async Task Upload_ValidPdf_StoresFileAndMetadata()
    {
        var booking = ArrangeBooking(out var owner);
        var content = Encoding.ASCII.GetBytes("%PDF-1.4 passport");

        var result = await _service.UploadDocumentAsync(Upload(booking.Id, content, "..\\..\\passport.pdf", "application/pdf", "Contract"), owner);

        result.IsSuccess.Should().BeTrue();
        result.Value.FileName.Should().Be("passport.pdf");
        result.Value.Category.Should().Be("Contract");
        result.Value.Sha256Checksum.Should().HaveLength(64);
        await _storage.Received(1).UploadAsync(Arg.Any<Stream>(), Arg.Is<string>(k => k.StartsWith("uploads/contract/") && k.EndsWith(".pdf")), "application/pdf", Arg.Any<CancellationToken>());
        await _documents.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Upload_ExecutableDisguisedAsPdf_IsRejected()
    {
        var booking = ArrangeBooking(out var owner);

        var result = await _service.UploadDocumentAsync(Upload(booking.Id, [0x4D, 0x5A, 0x90, 0x00], "virus.pdf", "application/pdf"), owner);

        result.Error.Code.Should().Be("Document.UnsupportedType");
        await _storage.DidNotReceiveWithAnyArgs().UploadAsync(default!, default!, default!);
    }

    [Fact]
    public async Task Upload_UnsupportedContentType_IsRejected()
    {
        var booking = ArrangeBooking(out var owner);

        var result = await _service.UploadDocumentAsync(Upload(booking.Id, [1, 2, 3], "script.html", "text/html"), owner);

        result.Error.Code.Should().Be("Document.UnsupportedType");
    }

    [Fact]
    public async Task Upload_UnknownCategory_IsRejected()
    {
        var booking = ArrangeBooking(out var owner);

        var result = await _service.UploadDocumentAsync(Upload(booking.Id, Encoding.ASCII.GetBytes("%PDF"), "a.pdf", "application/pdf", "Secret"), owner);

        result.Error.Code.Should().Be("Document.InvalidCategory");
    }

    [Fact]
    public async Task Upload_TooLargeFile_IsRejected()
    {
        var booking = ArrangeBooking(out var owner);
        var command = new UploadDocumentCommand(booking.Id, Stream.Null, DocumentApplicationService.MaxUploadSizeBytes + 1, "a.pdf", "application/pdf", null);

        var result = await _service.UploadDocumentAsync(command, owner);

        result.Error.Code.Should().Be("Document.TooLarge");
    }

    [Fact]
    public async Task Upload_ToForeignBooking_ReturnsNotFound()
    {
        var booking = ArrangeBooking(out _);

        var result = await _service.UploadDocumentAsync(
            Upload(booking.Id, Encoding.ASCII.GetBytes("%PDF"), "a.pdf", "application/pdf"),
            TestData.Customer("stranger@example.com"));

        result.Error.Code.Should().Be("Booking.NotFound");
    }

    [Fact]
    public async Task Upload_WhenMetadataSaveFails_DeletesStoredFile()
    {
        var booking = ArrangeBooking(out var owner);
        _documents.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns<Task>(_ => throw new InvalidOperationException("db down"));

        var act = () => _service.UploadDocumentAsync(Upload(booking.Id, Encoding.ASCII.GetBytes("%PDF"), "a.pdf", "application/pdf"), owner);

        await act.Should().ThrowAsync<InvalidOperationException>();
        await _storage.Received(1).DeleteAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GenerateVoucher_ForCancelledBooking_ReturnsConflict()
    {
        var booking = ArrangeBooking(out var owner);
        booking.Cancel(booking.Tour!, TestData.Now);

        var result = await _service.GenerateBookingVoucherAsync(booking.Id, owner);

        result.Error.Code.Should().Be("Document.BookingCancelled");
    }

    [Fact]
    public async Task GenerateVoucher_ForOwnBooking_StoresPdf()
    {
        var booking = ArrangeBooking(out var owner);

        var result = await _service.GenerateBookingVoucherAsync(booking.Id, owner);

        result.Value.Category.Should().Be(nameof(DocumentCategory.BookingVoucher));
        result.Value.ContentType.Should().Be("application/pdf");
    }

    [Fact]
    public async Task Download_DocumentOfForeignBooking_ReturnsNotFound()
    {
        var booking = ArrangeBooking(out _);
        var doc = new StoredDocument(booking.Id, "a.pdf", "application/pdf", 4, "k", "hash", DocumentCategory.Contract);
        _documents.GetByIdAsync(doc.Id, Arg.Any<CancellationToken>()).Returns(doc);

        var result = await _service.DownloadDocumentAsync(doc.Id, TestData.Customer("stranger@example.com"));

        result.Error.Code.Should().Be("Document.NotFound");
        await _storage.DidNotReceiveWithAnyArgs().DownloadAsync(default!);
    }

    [Fact]
    public async Task Download_WhenFileMissingInStorage_ReturnsNotFound()
    {
        var booking = ArrangeBooking(out var owner);
        var doc = new StoredDocument(booking.Id, "a.pdf", "application/pdf", 4, "k", "hash", DocumentCategory.Contract);
        _documents.GetByIdAsync(doc.Id, Arg.Any<CancellationToken>()).Returns(doc);
        _storage.DownloadAsync("k", Arg.Any<CancellationToken>()).Returns((Stream?)null);

        var result = await _service.DownloadDocumentAsync(doc.Id, owner);

        result.Error.Code.Should().Be("Document.FileMissing");
    }
}
