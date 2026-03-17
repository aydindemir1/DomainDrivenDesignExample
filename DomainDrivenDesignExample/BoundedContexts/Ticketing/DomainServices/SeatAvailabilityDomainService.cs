using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.SeatHoldAggregate;
using DomainDrivenDesignExample.API.SharedKernels.ValueObjects;

namespace DomainDrivenDesignExample.API.BoundedContexts.Ticketing.DomainServices
{
    public class SeatAvailabilityDomainService
    {
        /// <summary>
        /// Verilen koltuğun müsait olup olmadığını kontrol eder.
        /// </summary>
        /// <param name="seatPosition">Kontrol edilecek koltuk</param>
        /// <param name="confirmedTicketIssuances">Onaylı biletler</param>
        /// <param name="activeSeatHolds">Aktif koltuk tutmaları (başka müşterilerin)</param>
        public bool IsSeatAvailable(
            SeatPosition seatPosition,
            IEnumerable<TicketIssuance> confirmedTicketIssuances,
            IEnumerable<SeatHold> activeSeatHolds)
        {
            var occupiedSeats = GetOccupiedSeats(confirmedTicketIssuances, activeSeatHolds);

            return !occupiedSeats.Any(s => s.Row == seatPosition.Row && s.Number == seatPosition.Number);
        }

        /// <summary>
        /// Tüm dolu koltukları döner.
        /// </summary>
        /// <param name="confirmedTicketIssuances">Onaylı biletler</param>
        /// <param name="activeSeatHolds">Aktif koltuk tutmaları</param>
        public IReadOnlyList<SeatPosition> GetOccupiedSeats(
            IEnumerable<TicketIssuance> confirmedTicketIssuances,
            IEnumerable<SeatHold> activeSeatHolds)
        {
            // 1. Onaylı biletlerden gelen dolu koltuklar
            var ticketSeats = confirmedTicketIssuances
                .SelectMany(t => t.TicketList)
                .Select(t => t.SeatPosition);

            // 2. Aktif koltuk tutmalarından gelen dolu koltuklar
            var holdSeats = activeSeatHolds
                .Where(h => h.IsHold()) // sadece aktif ve süresi dolmamış olanlar
                .Select(h => h.SeatPosition);

            // 3. Birleştir ve tekilleştir
            return ticketSeats
                .Concat(holdSeats)
                .DistinctBy(s => (s.Row, s.Number))
                .ToList()
                .AsReadOnly();
        }

        /// <summary>
        /// Verilen koltukların herhangi birinin dolu olup olmadığını kontrol eder.
        /// </summary>
        public (bool HasConflict, SeatPosition? ConflictingSeat) CheckSeatsAvailability(
            IEnumerable<SeatPosition> seatsToCheck,
            IEnumerable<TicketIssuance> confirmedTicketIssuances,
            IEnumerable<SeatHold> activeSeatHolds)
        {
            var occupiedSeats = GetOccupiedSeats(confirmedTicketIssuances, activeSeatHolds);

            foreach (var seat in seatsToCheck)
            {
                if (occupiedSeats.Any(s => s.Row == seat.Row && s.Number == seat.Number))
                {
                    return (true, seat);
                }
            }

            return (false, null);
        }
    }
}
