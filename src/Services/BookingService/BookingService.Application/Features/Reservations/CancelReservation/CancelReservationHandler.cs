using BookingService.Application.Interfaces.External.Flight;
using BookingService.Application.Interfaces.Persistence;
using BookingService.Domain.Reservations;
using BuildingBlocks.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Features.Reservations.CancelReservation;

public sealed class CancelReservationHandler(
    IReservationRepository reservations,
    IFlightServiceClient flights,
    IUnitOfWork uow
) : IRequestHandler<CancelReservationCommand>
{
    public async Task Handle(CancelReservationCommand req, CancellationToken ct)
    {
        var r = await reservations.GetByIdAsync(req.ReservationId, track: true, ct)
                ?? throw new NotFoundException("Reservation", req.ReservationId);

        foreach (var f in r.Flights.Where(x => x.Status == FlightHoldStatus.Held))
        {
            await flights.CancelAsync(new UnifiedCancelRequestDto(f.ReservationReference, f.ProviderCode), ct);

            f.MarkCancel(DateTime.UtcNow);
        }

        r.MarkPaymentFailed();
        r.MarkCancelled(DateTime.UtcNow);
        await uow.SaveChangesAsync(ct);

        // optionally publish ReservationCancelledEvent
    }
}
