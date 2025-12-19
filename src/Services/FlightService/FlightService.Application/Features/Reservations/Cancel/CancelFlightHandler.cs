

using FlightService.Application.Interfaces.External;
using FlightService.Application.Interfaces.Persistence;
using FlightService.Domain.Entities;

namespace FlightService.Application.Features.Reservations.Cancel;

public sealed class CancelFlightHandler(
    IFlightReservationRepository reservations,
    IFlightRepository flights,
    IFlightProviderResolver providerResolver,
    IUnitOfWork uow
) : IRequestHandler<CancelFlightCommand, UnifiedCancelResponseDto>
{
    public async Task<UnifiedCancelResponseDto> Handle(CancelFlightCommand req, CancellationToken ct)
    {

        var now = DateTime.UtcNow;

        var id = Guid.Parse(req.ReservationReference);
        var res = await reservations.GetByIdAsync(id, track: true, ct)
                  ?? throw new NotFoundException("FlightReservation", id);

        // Idempotency: already cancelled
        if (res.IsCancelled)
        {
            return new UnifiedCancelResponseDto(
                Mode: res.ProviderCode is null ? "Internal" : "Provider",
                ProviderCode: res.ProviderCode,
                CancelledAtUtc: res.CancelledAtUtc!.Value,
                Message: res.CancellationReason
            );
        }

        if (res.ProviderCode is null)
        {
            // INTERNAL: release seats and cancel the reservation
            var flight = await flights.GetByIdAsync(res.FlightId, track: true, ct)
                        ?? throw new NotFoundException("Flight", res.FlightId);

            // domain: give seats back
            flight.ReleaseSeats(res.Seats);

            res.MarkCancelled(now, "Internal hold cancelled");
        }
        else
        {
            // PROVIDER: cancel via provider, then persist locally
            var provider = providerResolver.Resolve(res.ProviderCode)
                           ?? throw new NotFoundException("Provider", res.ProviderCode);

            if (string.IsNullOrWhiteSpace(res.ProviderReservationRef))
                throw new InvalidOperationException("Provider reservation reference is missing.");

            var r = await provider.CancelReservationAsync(res.ProviderReservationRef, ct);

            // Persist provider cancellation info locally
            res.MarkCancelled(r.CancelledAtUtc, r.ProviderMessage);
        }

        await uow.SaveChangesAsync(ct);

        return new UnifiedCancelResponseDto(
            Mode: res.ProviderCode is null ? "Internal" : "Provider",
            ProviderCode: res.ProviderCode,
            CancelledAtUtc: res.CancelledAtUtc!.Value,
            Message: res.CancellationReason
        );
    }
}