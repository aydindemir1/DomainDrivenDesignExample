using DomainDrivenDesignExample.API.SharedKernels.Repositories;
using DomainDrivenDesignExample.API.SharedKernels.ValueObjects;

namespace DomainDrivenDesignExample.API.BoundedContexts.Ticketing.SeatHoldAggregate
{
    public interface ISeatHoldRepository : IGenericRepository<SeatHold>
    {
        Task<List<SeatHold>> GetConfirmedListByScheduleIdAndScreeningDate(Guid scheduledMovieShowId,
            DateOnly ScreeningDate);

        Task DeleteByCustomerAndSeatsAsync(Guid customerId, List<SeatPosition> seatPositions, DateOnly screeningDate,
            CancellationToken cancellationToken = default);
    }
}
