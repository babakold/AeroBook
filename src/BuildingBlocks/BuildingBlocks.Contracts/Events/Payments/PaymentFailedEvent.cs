namespace BuildingBlocks.Contracts.Events.Payments;

public sealed record PaymentFailedEvent(
    Guid PaymentId,
    Guid ReservationId,
    decimal Amount,
    string Currency,
    string Reason,
    string CustomerEmail,                 // ← include if you can
    DateTime OccurredAtUtc);