using MassTransit;
using TravelAgency.Application.Bookings;

namespace TravelAgency.Notifications.Worker;

public sealed class SendNotificationOnBookingCancelledConsumer(
    ILogger<SendNotificationOnBookingCancelledConsumer> logger) : IConsumer<BookingCancelledEvent>
{
    public async Task Consume(ConsumeContext<BookingCancelledEvent> context)
    {
        var message = context.Message;

        // Имитация обращения к SMTP-шлюзу / Telegram Bot API.
        await Task.Delay(300, context.CancellationToken);

        logger.LogInformation(
            "Уведомление об отмене брони {BookingId} отправлено на {CustomerEmail}",
            message.BookingId,
            message.CustomerEmail);
    }
}
