namespace BuildingBlocks.Contracts.Payments;

public sealed record CreatePaymentResponseDto(
    Guid PaymentId,
    PaymentStatus Status,
    string? ProviderPaymentId,
    DateTime CreatedAtUtc
);