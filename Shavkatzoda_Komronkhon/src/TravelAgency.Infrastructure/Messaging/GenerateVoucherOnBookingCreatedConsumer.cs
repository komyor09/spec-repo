using MassTransit;
using Microsoft.Extensions.Logging;
using TravelAgency.Application.Bookings;
using TravelAgency.Application.Documents;

namespace TravelAgency.Infrastructure.Messaging;

/// <summary>Фоновая генерация PDF-ваучера после создания брони.</summary>
public sealed class GenerateVoucherOnBookingCreatedConsumer(
    IDocumentApplicationService documentService,
    ILogger<GenerateVoucherOnBookingCreatedConsumer> logger) : IConsumer<BookingCreatedEvent>
{
    public async Task Consume(ConsumeContext<BookingCreatedEvent> context)
    {
        var message = context.Message;
        logger.LogInformation("Генерация PDF-ваучера для брони {BookingId}", message.BookingId);

        var result = await documentService.GenerateBookingVoucherAsync(message.BookingId, context.CancellationToken);
        if (result.IsFailure)
        {
            logger.LogError(
                "Не удалось сгенерировать ваучер для брони {BookingId}: {ErrorCode} — {ErrorMessage}",
                message.BookingId,
                result.Error.Code,
                result.Error.Description);
            return;
        }

        logger.LogInformation("PDF-ваучер {DocumentId} для брони {BookingId} создан", result.Value.Id, message.BookingId);
    }
}
