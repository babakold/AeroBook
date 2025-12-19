namespace FlightService.Infrastructure.Persistence.Repositories;

public class FlightReservationRepository : IFlightReservationRepository
{
    private readonly FlightDbContext _db;
    public FlightReservationRepository(FlightDbContext db) => _db = db;

    public Task<FlightReservation?> GetByIdAsync(Guid id, bool track = true, CancellationToken ct = default)
        => (track ? _db.FlightReservations : _db.FlightReservations.AsNoTracking())
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<FlightReservation?> FindByFlightAndExternalAsync(Guid flightId, string externalBookingId, bool track = true, CancellationToken ct = default)
        => (track ? _db.FlightReservations : _db.FlightReservations.AsNoTracking())
            .FirstOrDefaultAsync(r => r.FlightId == flightId && r.ExternalBookingId == externalBookingId, ct);

    public Task AddAsync(FlightReservation reservation, CancellationToken ct = default)
        => _db.FlightReservations.AddAsync(reservation, ct).AsTask();
}
