using MassTransit;
using TravelAgency.Application.Interfaces;

namespace TravelAgency.Infrastructure.Messaging;

public sealed class MassTransitEventBus(IPublishEndpoint publishEndpoint) : IEventBus
{
    private static readonly TimeSpan PublishTimeout = TimeSpan.FromSeconds(5);

    public async Task PublishAsync<TEvent>(TEvent message, CancellationToken ct = default)
        where TEvent : class
    {
        // Без таймаута публикация при недоступном брокере может «висеть» до отмены HTTP-запроса.
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(PublishTimeout);
        await publishEndpoint.Publish(message, timeout.Token);
    }
}
