

using BuildingBlocks.Contracts.Payments;

namespace PaymentService.Api.Models;


public sealed class Payment
{
    public Guid Id { get; private set; }
    public Guid ReservationId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = default!;
    public PaymentStatus Status { get; private set; }
    public string? ProviderPaymentId { get; private set; }
    public string? FailureReason { get; private set; }
    public string IdempotencyKey { get; private set; } = default!;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    private Payment() { }

    public static Payment Create(Guid reservationId, decimal amount, string currency, string idempotencyKey, DateTime now)
        => new()
        {
            Id = Guid.NewGuid(),
            ReservationId = reservationId,
            Amount = amount,
            Currency = currency,
            IdempotencyKey = idempotencyKey,
            Status = PaymentStatus.Initiated,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

    public void MarkCaptured(string providerPaymentId, DateTime now)
    {
        Status = PaymentStatus.Captured;
        ProviderPaymentId = providerPaymentId;
        UpdatedAtUtc = now;
    }

    public void MarkFailed(string reason, DateTime now)
    {
        Status = PaymentStatus.Failed;
        FailureReason = reason;
        UpdatedAtUtc = now;
    }

    public void MarkRefunded(DateTime now)
    {
        Status = PaymentStatus.Refunded;
        UpdatedAtUtc = now;
    }
}

