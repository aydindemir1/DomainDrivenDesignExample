using DomainDrivenDesignExample.API.SharedKernels;
using MassTransit;

namespace DomainDrivenDesignExample.API.Infrastructure.MessageBroker
{
    public class IntegrationEventBus(IPublishEndpoint publishEndpoint) : IIntegrationEventBus
    {
        public Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default)
            where T : IIntegrationEvent
        {
            return publishEndpoint.Publish(integrationEvent, cancellationToken);
        }
    }
}
