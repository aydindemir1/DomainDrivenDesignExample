using DomainDrivenDesignExample.API.SharedKernels;
using MassTransit;

namespace DomainDrivenDesignExample.API.Infrastructure.MessageBroker
{
    public class MassTransitConsumerAdapter<TMessage>(IIntegrationEventHandler<TMessage> handler) : IConsumer<TMessage>
    where TMessage : class, IIntegrationEvent
    {
        public async Task Consume(ConsumeContext<TMessage> context)
        {
            await handler.HandleAsync(context.Message, context.CancellationToken);
        }
    }
}
