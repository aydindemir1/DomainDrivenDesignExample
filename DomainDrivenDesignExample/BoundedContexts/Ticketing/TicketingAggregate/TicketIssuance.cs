using DomainDrivenDesignExample.API.SharedKernels;

namespace DomainDrivenDesignExample.API.BoundedContexts.Ticketing
{
    public class TicketIssuance : AggregateRoot<Guid>
    {
        public decimal TotalPrice { get; set; }

        public Guid CustomerId { get; set; }


        //Navigation property
        public List<Ticket> Tickets { get; set; }
    }
}
