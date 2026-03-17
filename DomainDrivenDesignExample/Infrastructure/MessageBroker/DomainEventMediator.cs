using DomainDrivenDesignExample.API.SharedKernels;
using MediatR;

namespace DomainDrivenDesignExample.API.Infrastructure.MessageBroker
{
    public class DomainEventMediator(IMediator mediator) : IDomainEventMediator
    {
        public Task PublishAsync<T>(T domainEvent, CancellationToken cancellationToken = default) where T : IDomainEvent
        {
            return mediator.Publish(domainEvent, cancellationToken);
        }
    }
}
