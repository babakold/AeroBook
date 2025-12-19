
using BookingService.Application.Interfaces.Persistence;
using BookingService.Domain.Reservations;
using BookingService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.Persistence.EfCore;

public sealed class ReservationRepository : IReservationRepository
{
    private readonly BookingDbContext _db;
    public ReservationRepository(BookingDbContext db) => _db = db;

    public async Task<Reservation?> GetByIdAsync(Guid id, bool track = true, CancellationToken ct = default)
    {
        IQueryable<Reservation> q = _db.Reservations
            .Include(r => r.Passengers)
            .Include(r => r.Flights)
            .AsSplitQuery();

        if (!track) q = q.AsNoTracking();
        return await q.FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public Task AddAsync(Reservation reservation, CancellationToken ct = default)
        => _db.Reservations.AddAsync(reservation, ct).AsTask();
}