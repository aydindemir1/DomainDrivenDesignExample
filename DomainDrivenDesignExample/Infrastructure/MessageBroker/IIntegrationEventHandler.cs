using DomainDrivenDesignExample.API.SharedKernels;

namespace DomainDrivenDesignExample.API.Infrastructure.MessageBroker
{
    public interface IIntegrationEventHandler<in TEvent> where TEvent : IIntegrationEvent
    {
        Task HandleAsync(TEvent message, CancellationToken cancellationToken = default);
    }
}
