using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightService.Domain.Entities;

public enum ReservationStatus { Held, Confirmed, Cancelled, Expired }

public sealed class FlightReservation : Aggregate<Guid>
{
    public Guid FlightId { get; private set; }
    public int Seats { get; private set; }
    public ReservationStatus Status { get; private set; } = ReservationStatus.Held;

    public DateTime? HoldUntilUtc { get; private set; }   // for temporary holds
    public string ExternalBookingId { get; private set; } = default!; // idempotency/correlation from BookingService
    public string? ConfirmationCode { get; private set; }
    public DateTime? ConfirmedAtUtc { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }
    // Provider-only
    public string? ProviderCode { get; private set; }
    public string? ProviderReservationRef { get; private set; } // PNR/order id
    public string? ProviderMessage { get; private set; }

    public byte[] RowVersion { get; private set; } = Array.Empty<byte>(); // EF concurrency

    private FlightReservation() { }

    public bool IsConfirmed => Status == ReservationStatus.Confirmed;
    public bool IsCancelled => Status == ReservationStatus.Cancelled;

    public static FlightReservation Hold(Guid id, Guid flightId, int seats, string externalBookingId, DateTime nowUtc, TimeSpan ttl)
        => new()
        {
            Id = id,
            FlightId = flightId,
            Seats = seats,
            ExternalBookingId = externalBookingId,
            HoldUntilUtc = nowUtc.Add(ttl),
            CreatedAt = nowUtc
        };

    public static FlightReservation CreateInternal(Guid flightId, string externalBookingId, DateTime nowUtc, TimeSpan ttl) =>
       new()
       {
           Id = Guid.NewGuid(),
           FlightId = flightId,
           ExternalBookingId = externalBookingId,
           Status = ReservationStatus.Held,
           CreatedAt = nowUtc,
           HoldUntilUtc = nowUtc.Add(ttl),
       };

    public static FlightReservation CreateProvider(
        string externalBookingId,
        string providerCode,
        string providerReservationRef,
        DateTime nowUtc,
        TimeSpan ttl,
        Guid? flightId = null,
        string? providerMessage = null) =>
        new()
        {
            Id = Guid.NewGuid(),
            FlightId = flightId ?? Guid.Empty, // or make FlightId nullable if you don’t have an internal flight
            ExternalBookingId = externalBookingId,
            ProviderCode = providerCode,
            ProviderReservationRef = providerReservationRef,
            ProviderMessage = providerMessage,
            Status = ReservationStatus.Held,
            CreatedAt = nowUtc,
            HoldUntilUtc = nowUtc.Add(ttl)
        };

    public void MarkConfirmed(string? confirmationCode, DateTime now)
    {
        if (Status is ReservationStatus.Confirmed) return;
        if (Status is not ReservationStatus.Held) throw new DomainException("Only held reservations can be confirmed.");
        Status = ReservationStatus.Confirmed;
        ConfirmationCode = confirmationCode ?? ConfirmationCode ?? "CONFIRMED";
        ConfirmedAtUtc = now;
        //AddDomainEvent(new FlightReservationConfirmedEvent(FlightId, Id, Seats, nowUtc));

    }

    public void MarkCancelled(DateTime whenUtc, string? reason = null)
    {
        if (IsCancelled) return; // idempotent
        if (IsConfirmed) throw new DomainException("Cannot cancel a confirmed reservation.");
        Status = ReservationStatus.Cancelled;
        CancelledAtUtc = whenUtc;
        CancellationReason = reason;
        //AddDomainEvent(new FlightReservationCancelledEvent(FlightId, Id, Seats, nowUtc, prev.ToString()));
    }

    public void Expire(DateTime nowUtc)
    {
        if (Status != ReservationStatus.Held) return;
        if (HoldUntilUtc is null || nowUtc <= HoldUntilUtc) return;
        Status = ReservationStatus.Expired;
        LastModifiedAt = nowUtc;
        //AddDomainEvent(new FlightHoldExpiredEvent(FlightId, Id, Seats, nowUtc));
    }
}