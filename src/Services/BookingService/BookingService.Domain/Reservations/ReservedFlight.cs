using BuildingBlocks.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Domain.Reservations;

public sealed class ReservedFlight : Entity<Guid>
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    // Internal vs provider
    public string ProviderCode { get; private set; } = default!; // "FlightService" for internal, otherwise external code
    public string? OfferId { get; private set; }                 // provider offer id (external)
    public Guid? InternalFlightId { get; private set; }          // internal flight id (internal)

    // Correlation with inventory/provider
    public string? ReservationReference { get; private set; }           // returned by provider or internal hold endpoint
    public string? ConfirmationCode { get; private set; }

    // Hold window (if any)
    public DateTime? HoldUntilUtc { get; private set; }

    // Snapshot of flight details at reservation time
    public string Airline { get; private set; } = default!;
    public string FlightNumber { get; private set; } = default!;
    public string Origin { get; private set; } = default!;
    public string Destination { get; private set; } = default!;
    public DateTime DepartureTime { get; private set; }
    public DateTime ArrivalTime { get; private set; }
    public string SeatClass { get; private set; } = "Economy";
    public int Seats { get; private set; }

    // Price snapshot
    public decimal PriceAmount { get; private set; }
    public string Currency { get; private set; } = "USD";

    public FlightHoldStatus Status { get; private set; } = FlightHoldStatus.Held;

    private ReservedFlight() { } // EF

    private ReservedFlight(
        string providerCode, string? offerId, Guid? internalFlightId,
        string airline, string flightNumber, string origin, string destination,
        DateTime dep, DateTime arr, string seatClass, int seats,
        decimal priceAmount, string currency,
        string? reservationReference, string? confirmationCode, DateTime? holdUntilUtc)
    {
        ProviderCode = providerCode;
        OfferId = offerId;
        InternalFlightId = internalFlightId;

        Airline = airline;
        FlightNumber = flightNumber;
        Origin = origin;
        Destination = destination;
        DepartureTime = dep;
        ArrivalTime = arr;
        SeatClass = seatClass;
        Seats = seats;

        PriceAmount = priceAmount;
        Currency = currency;

        ReservationReference = reservationReference;
        ConfirmationCode = confirmationCode;
        HoldUntilUtc = holdUntilUtc;
    }

    public static ReservedFlight FromInternal(
        Guid internalFlightId,
        string airline, string flightNumber, string origin, string destination,
        DateTime dep, DateTime arr, string seatClass, int seats,
        decimal priceAmount, string currency,
        string reservationReference, string? confirmationCode, DateTime? holdUntilUtc)
        => new("FlightService", null, internalFlightId, airline, flightNumber, origin, destination,
               dep, arr, seatClass, seats, priceAmount, currency, reservationReference, confirmationCode, holdUntilUtc);

    public static ReservedFlight FromProvider(
        string providerCode, string offerId,
        string airline, string flightNumber, string origin, string destination,
        DateTime dep, DateTime arr, string seatClass, int seats,
        decimal priceAmount, string currency,
        string reservationReference, string confirmationCode, DateTime? holdUntilUtc)
        => new(providerCode, offerId, null, airline, flightNumber, origin, destination,
               dep, arr, seatClass, seats, priceAmount, currency, reservationReference, confirmationCode, holdUntilUtc);

    public void MarkConfirmed(DateTime confirmedDate ,string? confirmationCode = null)
    {
        if (Status is FlightHoldStatus.Cancelled or FlightHoldStatus.Expired or FlightHoldStatus.Failed)
            throw new InvalidOperationException("Cannot confirm a non-active hold.");
        Status = FlightHoldStatus.Confirmed;
        if (!string.IsNullOrWhiteSpace(confirmationCode))
            ConfirmationCode = confirmationCode;
        LastModifiedAt = confirmedDate;
    }

    public void MarkCancel(DateTime cancelDate)
    {
        if (Status is FlightHoldStatus.Confirmed or FlightHoldStatus.Cancelled) return;
        Status = FlightHoldStatus.Cancelled;
        LastModifiedAt = cancelDate;

    }

    public void Expire()
    {
        if (Status != FlightHoldStatus.Held) return;
        Status = FlightHoldStatus.Expired;
    }

    public void Fail()
    {
        if (Status is FlightHoldStatus.Confirmed) return;
        Status = FlightHoldStatus.Failed;
    }
}

