using BuildingBlocks.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Domain.Reservations;

public sealed class Reservation : Aggregate<Guid>
{
    private readonly List<Passenger> _passengers = new();
    private readonly List<ReservedFlight> _flights = new();

    public ReservationStatus Status { get; private set; } = ReservationStatus.Draft;

    public IReadOnlyList<Passenger> Passengers => _passengers;
    public IReadOnlyList<ReservedFlight> Flights => _flights;

    // audit & concurrency
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    // payment
    public Guid? PaymentId { get; private set; }
    public string? PaymentProviderId { get; private set; }
    public DateTime? PaidAtUtc { get; private set; }
    public bool IsPaid => PaidAtUtc.HasValue;

    public DateTime? ConfirmedAtUtc { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }

    public DateTime? PaymentFailedAtUtc { get; private set; }
    public string? PaymentFailureReason { get; private set; }

    private Reservation() { } // EF
    private Reservation(Guid id, DateTime nowUtc) { Id = id; CreatedAtUtc = UpdatedAtUtc = nowUtc; }

    public static Reservation Create(Guid id, DateTime nowUtc) => new(id, nowUtc);

    public void AddPassenger(string first, string last, DateTime dob, string gender, string email, string phone)
    {
        _passengers.Add(new Passenger(first, last, dob, gender, email, phone));
        Touch();
    }

    public void AddReservedFlight(ReservedFlight rf)
    {
        _flights.Add(rf);
        if (Status == ReservationStatus.Draft) Status = ReservationStatus.Held;
        Touch();
    }

    public void ConfirmFlight(Guid reservedFlightId, string? confirmationCode = null)
    {
        var rf = _flights.FirstOrDefault(x => x.Id == reservedFlightId)
                 ?? throw new InvalidOperationException("Reserved flight not found.");
        rf.MarkConfirmed(DateTime.UtcNow ,confirmationCode);
        if (_flights.All(x => x.Status == FlightHoldStatus.Confirmed))
            Status = ReservationStatus.Confirmed;
        Touch();
    }

    public void CancelFlight(Guid reservedFlightId)
    {
        var rf = _flights.FirstOrDefault(x => x.Id == reservedFlightId)
                 ?? throw new InvalidOperationException("Reserved flight not found.");
        rf.MarkCancel(DateTime.UtcNow);
        if (_flights.All(x => x.Status is FlightHoldStatus.Cancelled or FlightHoldStatus.Expired or FlightHoldStatus.Failed))
            Status = ReservationStatus.Cancelled;
        Touch();
    }

    public void MarkFailed(string? reason = null)
    {
        Status = ReservationStatus.Failed;
        Touch();
        // optionally store reason in a domain event/outbox
    }

    public void Touch() => UpdatedAtUtc = DateTime.UtcNow;

    public void MarkPaymentCaptured(Guid paymentId, string providerPaymentId, DateTime nowUtc)
    {
        PaymentId = paymentId;
        PaymentProviderId = providerPaymentId;
        PaidAtUtc = nowUtc;
        // optionally raise ReservationPaidEvent
    }

    public void MarkPaymentFailed() => MarkPaymentFailed(DateTime.UtcNow, null);

    public void MarkPaymentFailed(DateTime nowUtc, string? reason)
    {
        // keep the first failure timestamp; subsequent calls won't overwrite it
        PaymentFailedAtUtc ??= nowUtc;

        if (!string.IsNullOrWhiteSpace(reason))
            PaymentFailureReason = reason;

        // don't downgrade terminal states
        if (Status is ReservationStatus.Confirmed or ReservationStatus.Cancelled)
            return;

        // idempotent: if already failed, nothing changes
        if (Status == ReservationStatus.PaymentFailed)
            return;

        Status = ReservationStatus.PaymentFailed;
    }
    public void MarkHeld() => Status = ReservationStatus.Held;

    public void MarkConfirmed(DateTime now)
    {
        Status = ReservationStatus.Confirmed;
        ConfirmedAtUtc = now;
    }

    public void MarkCancelled(DateTime now)
    {
        Status = ReservationStatus.Cancelled;
        CancelledAtUtc = now;
    }
}
