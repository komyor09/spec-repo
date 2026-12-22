using MassTransit;
using TravelAgency.Notifications.Worker;

var builder = Host.CreateApplicationBuilder(args);

var rabbit = builder.Configuration.GetSection("Messaging");

builder.Services.AddMassTransit(bus =>
{
    bus.SetKebabCaseEndpointNameFormatter();

    // Каждый consumer получает отдельную очередь (send-notification-on-booking-created и т.д.),
    // поэтому уведомления не конкурируют с генерацией ваучеров в API.
    bus.AddConsumer<SendNotificationOnBookingCreatedConsumer>();
    bus.AddConsumer<SendNotificationOnBookingCancelledConsumer>();

    bus.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbit["Host"] ?? "localhost", rabbit["VirtualHost"] ?? "/", h =>
        {
            h.Username(rabbit["Username"] ?? "guest");
            h.Password(rabbit["Password"] ?? "guest");
        });

        cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(2)));
        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();
host.Run();
