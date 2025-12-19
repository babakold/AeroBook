

using FlightService.Application.Interfaces.External;
using FlightService.Application.Interfaces.Persistence;
using FlightService.Domain.Entities;

namespace FlightService.Application.Features.Reservations.Confirm;

public sealed class ConfirmFlightHandler(
    IFlightReservationRepository reservations,
    IFlightProviderResolver providerResolver,
    IUnitOfWork uow
) : IRequestHandler<ConfirmFlightCommand, UnifiedConfirmResponseDto>
{
    public async Task<UnifiedConfirmResponseDto> Handle(ConfirmFlightCommand req, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        var id = Guid.Parse(req.ReservationReference);
        var res = await reservations.GetByIdAsync(id, track: true, ct)
                  ?? throw new NotFoundException("FlightReservation", id);

        // already confirmed
        if (res.IsConfirmed)
        {
            return new UnifiedConfirmResponseDto(
                Mode: res.ProviderCode is null ? "Internal" : "Provider",
                ProviderCode: res.ProviderCode ?? "FlightService",
                ConfirmationCode: res.ConfirmationCode ?? res.Id.ToString(),
                ConfirmedAtUtc: res.ConfirmedAtUtc.Value
            );
        }

        if (res.ProviderCode is null)
        {
            // INTERNAL
            res.MarkConfirmed(res.ConfirmationCode, now);
        }
        else
        {
            // PROVIDER (use the reservation’s stored provider reference)
            var provider = providerResolver.Resolve(res.ProviderCode)
                           ?? throw new NotFoundException("Provider", res.ProviderCode);

            if (string.IsNullOrWhiteSpace(res.ProviderReservationRef))
                throw new InvalidOperationException("Provider reservation reference is missing.");

            var r = await provider.ConfirmReservationAsync(res.ProviderReservationRef, ct);

            // Persist provider confirmation details
            res.MarkConfirmed(r.ConfirmationCode, r.ConfirmedAtUtc);
        }

        await uow.SaveChangesAsync(ct);

        return new UnifiedConfirmResponseDto(
            Mode: res.ProviderCode is null ? "Internal" : "Provider",
            ProviderCode: res.ProviderCode ?? "FlightService",
            ConfirmationCode: res.ConfirmationCode ?? res.Id.ToString(),
            ConfirmedAtUtc: res.ConfirmedAtUtc.Value
        );
    }
}