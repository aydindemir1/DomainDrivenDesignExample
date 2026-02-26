namespace DomainDrivenDesignExample.API.SharedKernels
{
    public interface IAggregateRoot
    {
        IReadOnlyCollection<IDomainEvent> DomainEvents { get; }


        IReadOnlyCollection<IIntegrationEvent> IntegrationEvents { get; }

        void ClearDomainEvents();
        void AddDomainEvent(IDomainEvent eventData);

        void ClearIntegrationEvents();
        void AddIntegrationEvent(IIntegrationEvent eventData);
    }
}
