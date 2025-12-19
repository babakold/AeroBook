using BookingService.Application.Interfaces.External.Flight;
using BookingService.Application.Interfaces.Persistence;
using BookingService.Application.Interfaces.Persistence.ReadModels;
using BookingService.Domain.Reservations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Features.Reservations.ReserveFlight;

public sealed class CreateReservationAndReserveFlightHandler(
    IReservationRepository reservations,
    IUnitOfWork uow,
    IFlightServiceClient flightClient, // typed HTTP client to FlightService
     IFlightSearchReadRepository searchRead
) : IRequestHandler<CreateReservationAndReserveFlightCommand, CreateReservationAndReserveFlightResult>
{
    public async Task<CreateReservationAndReserveFlightResult> Handle(
        CreateReservationAndReserveFlightCommand req,
        CancellationToken ct)
    {
        // 1) Load or create Reservation
        var now = DateTime.UtcNow;
        var isNew = !req.ReservationId.HasValue || req.ReservationId == Guid.Empty;
        var reservationId = isNew ? Guid.NewGuid() : req.ReservationId!.Value;

        Reservation reservation;
        if (isNew)
        {
            reservation = Reservation.Create(reservationId, now);
            var pax = req.Reserve.Passengers ?? throw new InvalidOperationException("Passengers required.");
            var contact = req.Reserve.Contact ?? throw new InvalidOperationException("Contact required.");
            foreach (var p in pax)
                reservation.AddPassenger(p.FirstName, p.LastName, p.BirthDate, p.Gender, contact.Email, contact.Phone);
            await reservations.AddAsync(reservation, ct);
        }
        else
        {
            reservation = await reservations.GetByIdAsync(reservationId, track: true, ct)
                           ?? throw new InvalidOperationException($"Reservation '{reservationId}' not found.");
        }

        // Get the flight offer snapshot from Mongo read model
        SearchFlightDto snapshot;
        var seats = req.Reserve.Seats ?? req.Reserve.Passengers?.Count ?? 1;
        if (string.IsNullOrWhiteSpace(req.Reserve.ProviderCode))
        {
            if (req.Reserve.FlightId is null) throw new ArgumentException("FlightId required for internal hold.");
            snapshot = await searchRead.GetInternalAsync(
                req.SearchResultId ?? throw new ArgumentException("SearchResultId required."),
                req.Reserve.FlightId.Value, ct)
                ?? throw new InvalidOperationException("Offer not found in search read model.");
        }
        else
        {
            snapshot = await searchRead.GetProviderAsync(
                req.SearchResultId ?? throw new ArgumentException("SearchResultId required."),
                req.Reserve.ProviderCode!, req.Reserve.OfferId ?? throw new ArgumentException("OfferId required."), ct)
                ?? throw new InvalidOperationException("Provider offer not found in search read model.");
        }

        // 2) Call FlightService unified reserve
        var reserveReq = req.Reserve with
        {
            ExternalBookingId = reservationId.ToString(),
            IdempotencyKey = reservationId.ToString()
        };

        var holdResp = await flightClient.ReserveAsync(reserveReq, ct);
        // reserveResp: Mode, ProviderCode, ReservationId, ConfirmationCode, CreatedAtUtc, RemainingSeats?, Metadata?

        // 3) Build ReservedFlight snapshot (internal vs provider)
        var seatClass = "Economy"; // adapt if your SearchFlightDto carries seat class
        ReservedFlight item = holdResp.Mode.Equals("Internal", StringComparison.OrdinalIgnoreCase)
            ? ReservedFlight.FromInternal(
                internalFlightId: req.Reserve.FlightId!.Value,
                airline: snapshot.Airline,
                flightNumber: snapshot.FlightNumber,
                origin: snapshot.Origin,
                destination: snapshot.Destination,
                dep: snapshot.DepartureTime,
                arr: snapshot.ArrivalTime,
                seatClass: seatClass,
                seats: seats,
                priceAmount: snapshot.PriceAmount,
                currency: snapshot.Currency,
                reservationReference: holdResp.ReservationId,
                confirmationCode: holdResp.ConfirmationCode,
                holdUntilUtc: null)
            : ReservedFlight.FromProvider(
                providerCode: holdResp.ProviderCode,
                offerId: req.Reserve.OfferId!,
                airline: snapshot.Airline,
                flightNumber: snapshot.FlightNumber,
                origin: snapshot.Origin,
                destination: snapshot.Destination,
                dep: snapshot.DepartureTime,
                arr: snapshot.ArrivalTime,
                seatClass: seatClass,
                seats: seats,
                priceAmount: snapshot.PriceAmount,
                currency: snapshot.Currency,
                reservationReference: holdResp.ReservationId,
                confirmationCode: holdResp.ConfirmationCode,
                holdUntilUtc: null);

        // 4) Add to aggregate and commit
        reservation.AddReservedFlight(item);
        await uow.SaveChangesAsync(ct);

        return new CreateReservationAndReserveFlightResult(
            ReservationId: reservation.Id,
            ReservedFlightId: item.Id,
            Mode: holdResp.Mode,
            ProviderCode: holdResp.ProviderCode,
            ReservationRef: holdResp.ReservationId,
            ConfirmationCode: holdResp.ConfirmationCode
        );
    }
}
