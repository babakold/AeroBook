namespace BuildingBlocks.Contracts.Payments;

public sealed record CreatePaymentRequestDto(
    Guid ReservationId,
    decimal Amount,
    string Currency,
    string PaymentMethodToken,
    string? IdempotencyKey
);