using DomainDrivenDesignExample.API.SharedKernels;
using DomainDrivenDesignExample.API.SharedKernels.ValueObjects;

namespace DomainDrivenDesignExample.API.BoundedContexts.Ticketing.TicketingAggregate.DomainEvents
{
    public record TicketIssuanceConfirmedEvent(Guid CustomerId, List<SeatPosition> SeatPositions, DateOnly ScreeningDate) : IDomainEvent;
}
