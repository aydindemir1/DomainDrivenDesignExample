using DomainDrivenDesignExample.API.SharedKernels.Repositories;

namespace DomainDrivenDesignExample.API.BoundedContexts.Ticketing
{
    public interface ITicketIssuanceRepository : IGenericRepository<TicketIssuance>
    {
        Task<List<TicketIssuance>> GetConfirmedTicketsIssuanceByScheduleIdAndScreeningDate(Guid scheduleId,
            DateOnly ScreeningDate);
    }
}
