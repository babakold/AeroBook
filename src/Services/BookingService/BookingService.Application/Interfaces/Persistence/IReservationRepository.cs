
using BookingService.Domain.Reservations;

namespace BookingService.Application.Interfaces.Persistence;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(Guid id, bool track = true, CancellationToken ct = default);
    Task AddAsync(Reservation reservation, CancellationToken ct = default);
}
