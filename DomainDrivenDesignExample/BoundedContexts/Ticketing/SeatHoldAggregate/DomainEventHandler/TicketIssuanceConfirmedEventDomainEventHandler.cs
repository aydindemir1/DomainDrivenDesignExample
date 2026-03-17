using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.SeatHoldAggregate;
using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.TicketingAggregate.DomainEvents;
using MediatR;

namespace DomainDrivenDesignExample.API.BoundedContexts.Ticketing.SeatHoldAggregate.DomainEventHandler
{
    public class TicketIssuanceConfirmedEventDomainEventHandler(ISeatHoldRepository seatHoldRepository, ILogger<TicketIssuanceConfirmedEventDomainEventHandler> logger) : INotificationHandler<TicketIssuanceConfirmedEvent>
    {
        public async Task Handle(TicketIssuanceConfirmedEvent notification, CancellationToken cancellationToken)
        {
            await seatHoldRepository.DeleteByCustomerAndSeatsAsync(
                notification.CustomerId,
                notification.SeatPositions,
                notification.ScreeningDate,
                cancellationToken);


            logger.LogInformation(
                "Ticket issuance confirmed and seat holds deleted for CustomerId: {CustomerId}, ScreeningDate: {ScreeningDate}, Seats: {SeatCount}",
                notification.CustomerId,
                notification.ScreeningDate,
                notification.SeatPositions.Count);
        }
    }
}
