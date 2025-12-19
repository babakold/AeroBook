using FlightService.Application.Features.Flights.ReserveSeats;
using FlightService.Application.Interfaces.External;
using FlightService.Application.Interfaces.Persistence;
using FlightService.Domain.Entities;

namespace FlightService.Application.Features.Reservations.ReserveFlight;

public class UnifiedReserveHandler(
    ISender sender,
    IFlightRepository flights,
    IFlightReservationRepository reservations,
    IFlightProviderResolver providerResolver,
    IUnitOfWork uow
    ): IRequestHandler<UnifiedReserveCommand, UnifiedReserveResultDto>
{
    public async Task<UnifiedReserveResultDto> Handle(UnifiedReserveCommand req, CancellationToken ct)
    {
        var isProvider =
         !string.IsNullOrWhiteSpace(req.ProviderCode) ||
         !string.IsNullOrWhiteSpace(req.OfferId);

        FlightReservation res;
        var now = DateTime.UtcNow;

        // ---------- PROVIDER PATH ----------
        if (isProvider)
        {
            if (string.IsNullOrWhiteSpace(req.ProviderCode))
                throw new ArgumentException("ProviderCode is required for provider reservations.", nameof(req.ProviderCode));
            if (string.IsNullOrWhiteSpace(req.OfferId))
                throw new ArgumentException("OfferId is required for provider reservations.", nameof(req.OfferId));
            if (req.Passengers is null || req.Contact is null)
                throw new ArgumentException("Passengers and Contact are required for provider reservations.");

            var provider = providerResolver.Resolve(req.ProviderCode!)
                ?? throw new NotFoundException($"Provider '{req.ProviderCode}' not found.");

            var presp = await provider.ReserveAsync(
                new ProviderReserveRequest(
                    OfferId: req.OfferId!,
                    Passengers: req.Passengers!,
                    Contact: req.Contact!,
                    PaymentToken: req.PaymentToken,
                    IdempotencyKey: req.IdempotencyKey
                ),
                ct);

            res = FlightReservation.CreateProvider(
                externalBookingId: req.ExternalBookingId,
                providerCode: provider.ProviderCode,
                providerReservationRef: presp.ReservationId,
                nowUtc: now,
                ttl: TimeSpan.FromMinutes(3),
                flightId: null
            );

            await reservations.AddAsync(res, ct);
            await uow.SaveChangesAsync(ct);  // <-- persist provider hold

            //return new UnifiedReserveResultDto(
            //    Mode: "Provider",
            //    ProviderCode: provider.ProviderCode,
            //    ReservationId: presp.ReservationId,
            //    ConfirmationCode: presp.ConfirmationCode,
            //    CreatedAtUtc: presp.CreatedAtUtc,
            //    RemainingSeats: null,
            //    Metadata: presp.Metadata
            //);
        }

        // ---------- INTERNAL PATH ----------
        if (req.FlightId is null || req.Seats is null)
            throw new ArgumentException("FlightId and Seats are required for internal reservations.");

        var seats = req.Seats ?? (req.Passengers?.Count ?? 1);
        if (seats <= 0) throw new ArgumentException("Seats must be > 0.");

        // choose correlation / idempotency token
        var externalId = string.IsNullOrWhiteSpace(req.ExternalBookingId)
            ? req.IdempotencyKey
            : req.ExternalBookingId;

        if (string.IsNullOrWhiteSpace(externalId))
            throw new ArgumentException("ExternalBookingId or IdempotencyKey is required for internal reservations.");

        // 1) short-circuit if already created 
        var existing = await reservations.FindByFlightAndExternalAsync(req.FlightId.Value, externalId!, true, ct);
        if (existing is not null)
        {
            return ToResponse(existing);
        }

        // 2) load flight and hold seats
        var flight = await flights.GetByIdAsync(req.FlightId.Value, track: true, ct)
                    ?? throw new InvalidOperationException($"Flight '{req.FlightId}' not found.");

        flight.HoldSeats(seats);

        // 3) create reservation with ExternalBookingId
        res = FlightReservation.CreateInternal(req.FlightId.Value, req.ExternalBookingId, now, ttl: TimeSpan.FromMinutes(3));

        await reservations.AddAsync(res, ct);
        await uow.SaveChangesAsync(ct);  // <-- persist internal hold + seat decrement

        return ToResponse(res);
    }

    private UnifiedReserveResultDto ToResponse(FlightReservation r) =>
       new(
           ReservationId: r.Id.ToString(),
           Mode: r.ProviderCode is null ? "Internal" : "Provider",
           ProviderCode: r.ProviderCode,
           ProviderReservationRef: r.ProviderReservationRef,
           ConfirmationCode: r.ConfirmationCode,
           CreatedAtUtc: r.CreatedAt.Value,
           ExpiresAtUtc: r.HoldUntilUtc.Value
       );
}
