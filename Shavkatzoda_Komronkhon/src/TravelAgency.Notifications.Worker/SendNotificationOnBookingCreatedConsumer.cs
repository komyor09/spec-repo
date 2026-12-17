using MassTransit;
using TravelAgency.Application.Bookings;

namespace TravelAgency.Notifications.Worker;

public sealed class SendNotificationOnBookingCreatedConsumer(
    ILogger<SendNotificationOnBookingCreatedConsumer> logger) : IConsumer<BookingCreatedEvent>
{
    public async Task Consume(ConsumeContext<BookingCreatedEvent> context)
    {
        var message = context.Message;
        logger.LogInformation(
            "Готовим письмо о бронировании {BookingId} для {CustomerEmail}",
            message.BookingId,
            message.CustomerEmail);

        // Имитация обращения к SMTP-шлюзу / Telegram Bot API.
        await Task.Delay(500, context.CancellationToken);

        logger.LogInformation(
            "Уведомление о бронировании тура {TourId} отправлено на {CustomerEmail}",
            message.TourId,
            message.CustomerEmail);
    }
}
