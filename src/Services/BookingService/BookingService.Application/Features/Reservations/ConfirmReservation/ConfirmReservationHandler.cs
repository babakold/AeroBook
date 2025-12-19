

using BookingService.Application.Interfaces.External.Flight;
using BookingService.Application.Interfaces.Persistence;
using BookingService.Domain.Reservations;
using BuildingBlocks.Exceptions;

namespace BookingService.Application.Features.Reservations.ConfirmReservation;

public sealed class ConfirmReservationHandler(
    IReservationRepository reservations,
    IFlightServiceClient flights,
    IUnitOfWork uow
) : IRequestHandler<ConfirmReservationCommand>
{
    public async Task Handle(ConfirmReservationCommand req, CancellationToken ct)
    {
        var r = await reservations.GetByIdAsync(req.ReservationId, track: true, ct)
                ?? throw new NotFoundException("Reservation", req.ReservationId);

        foreach (var f in r.Flights.Where(x => x.Status != FlightHoldStatus.Confirmed))
        {
            var resp = await flights.ConfirmAsync(
                new UnifiedConfirmRequestDto(f.ReservationReference, f.ProviderCode), ct);

            f.MarkConfirmed(DateTime.UtcNow, resp.ConfirmationCode);
        }

        r.MarkConfirmed(DateTime.UtcNow);
        await uow.SaveChangesAsync(ct);

        // optionally publish ReservationConfirmedEvent for NotificationService

    }
}
