using DomainDrivenDesignExample.API.SharedKernels;

namespace DomainDrivenDesignExample.API.Infrastructure.MessageBroker
{
    public interface IDomainEventMediator
    {


        Task PublishAsync<T>(T domainEvent, CancellationToken cancellationToken = default) where T : IDomainEvent;
    }
}
