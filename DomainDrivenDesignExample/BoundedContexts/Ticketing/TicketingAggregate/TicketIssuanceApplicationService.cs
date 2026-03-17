using DomainDrivenDesignExample.API.BoundedContexts.Catalog.SupplierCustomerContextMap;
using DomainDrivenDesignExample.API.BoundedContexts.Scheduling.Services.SupplierCustomerContextMap;
using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.DomainServices;
using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.SeatHoldAggregate;
using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.TicketingAggregate;
using DomainDrivenDesignExample.API.Endpoints.Ticketing.TicketIssuance.Create;
using DomainDrivenDesignExample.API.SharedKernels;
using DomainDrivenDesignExample.API.SharedKernels.ValueObjects;

namespace DomainDrivenDesignExample.API.BoundedContexts.Ticketing.Aggregate
{

    public record CreateTicketIssuanceResponse(Guid CreatedTicketIssuanceId);

    public class TicketIssuanceApplicationService(
        ITicketIssuanceRepository ticketIssuanceRepository,
        IUnitOfWork unitOfWork,
        ISeatHoldRepository seatHoldRepository,
        IUserContext userContext,
        IScheduleQueryService scheduleQueryService,
        ICatalogQueryService catalogQueryService,
        SeatAvailabilityDomainService seatAvailabilityDomainService) : ITicketIssuanceApplicationService
    {
        public async Task<AppResult<CreateTicketIssuanceResponse>> Create(CreateTicketIssuanceRequest request)
        {
            var customerId = userContext.UserId;

            var scheduleInfo = await scheduleQueryService.GetScheduleInfo(request.ScheduledMovieShowId);

            if (scheduleInfo.IsFail)
                return AppResult<CreateTicketIssuanceResponse>.Error(scheduleInfo.ProblemDetails!);

            var catalogInfo =
                await catalogQueryService.GetCinemaInfo(scheduleInfo.Data!.CinemaHallId, scheduleInfo.Data.MovieId);

            if (catalogInfo.IsFail)
                return AppResult<CreateTicketIssuanceResponse>.Error(catalogInfo.ProblemDetails!);

            // Kullanıcının koltuk tutmalarını getir
            var userSeatHoldList = (await seatHoldRepository.WhereAsync(x =>
                    x.CustomerId == customerId &&
                    x.ScheduledMovieShowId == request.ScheduledMovieShowId &&
                    x.ScreeningDate == request.ScreeningDate))
                .ToList();

            // Onaylı biletleri getir (Application Service'in sorumluluğu)
            var confirmedTicketIssuances =
                await ticketIssuanceRepository.GetConfirmedTicketsIssuanceByScheduleIdAndScreeningDate(
                    request.ScheduledMovieShowId,
                    request.ScreeningDate);

            // Başka müşterilerin aktif koltuk tutmalarını getir (Application Service'in sorumluluğu)
            var otherCustomerSeatHolds =
                (await seatHoldRepository.GetConfirmedListByScheduleIdAndScreeningDate(
                    request.ScheduledMovieShowId,
                    request.ScreeningDate))
                .Where(x => x.CustomerId != customerId)
                .ToList();

            // Domain Service: Pure business logic - aggregate'ler parametre olarak verilir
            // Repository yok, dış bağımlılık yok, sadece iş kuralı
            var seatsToCheck = userSeatHoldList.Select(h => h.SeatPosition);


            var (hasConflict, conflictingSeat) = seatAvailabilityDomainService.CheckSeatsAvailability(
                seatsToCheck,
                confirmedTicketIssuances,
                otherCustomerSeatHolds);

            if (hasConflict)
            {
                return AppResult<CreateTicketIssuanceResponse>.Error(new AppProblemDetails
                {
                    Title = "Seat Unavailable",
                    Detail = $"Seat {conflictingSeat} is already taken.",
                    Status = 409
                });
            }

            var newTicketIssuance =
                new TicketIssuance(request.ScheduledMovieShowId, customerId, request.ScreeningDate);

            //foreach (var seat in userSeatHoldList)
            //    newTicketIssuance.AddTicket(seat.SeatPosition, scheduleInfo.Data.TicketPrice);

            foreach (var seat in userSeatHoldList)
            {
                var copiedSeatPosition = new SeatPosition(
                    seat.SeatPosition.Row,
                    seat.SeatPosition.Number);

                var copiedPrice = new Price(
                    scheduleInfo.Data.TicketPrice.Amount,
                    scheduleInfo.Data.TicketPrice.Currency);

                newTicketIssuance.AddTicket(copiedSeatPosition, copiedPrice);
            }

            var number = newTicketIssuance.TicketList.Count();

            var debugTicketCount = newTicketIssuance.TicketList.Count;

            var debugTickets = newTicketIssuance.TicketList
                .Select(t => new
                {
                    TicketId = t.Id,
                    PriceIsNull = t.Price == null,
                    SeatPositionIsNull = t.SeatPosition == null,
                    Amount = t.Price != null ? t.Price.Amount : (decimal?)null,
                    Currency = t.Price != null ? t.Price.Currency : null,
                    Row = t.SeatPosition != null ? t.SeatPosition.Row : null,
                    Number = t.SeatPosition != null ? t.SeatPosition.Number : (int?)null
                })
                .ToList();

            await unitOfWork.CommitAsync();

            await ticketIssuanceRepository.AddAsync(newTicketIssuance);

            await unitOfWork.CommitAsync();




            newTicketIssuance.Confirm();
            await unitOfWork.CommitAsync();



            return AppResult<CreateTicketIssuanceResponse>.SuccessAsCreated(
                new CreateTicketIssuanceResponse(newTicketIssuance.Id), string.Empty);
        }
    }
}
