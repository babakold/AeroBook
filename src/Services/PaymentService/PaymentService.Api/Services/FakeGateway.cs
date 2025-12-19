using PaymentService.Api.Services.Interfaces;

namespace PaymentService.Api.Services;

public sealed class FakeGateway : IPaymentGateway
{
    public Task<(bool ok, string? providerPaymentId, string? error)> ChargeAsync(
        decimal amount, string currency, string paymentMethodToken, string idempotencyKey, CancellationToken ct = default)
    {
        // Dev stub: fail if token starts with "fail"
        if (paymentMethodToken.StartsWith("fail", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult((false, (string?)null, "Card declined"));

        var providerId = $"FAKE-{Guid.NewGuid():N}";
        return Task.FromResult((true, providerId, (string?)null));
    }

    public Task<(bool ok, string? error)> RefundAsync(
        string providerPaymentId, decimal amount, string currency, CancellationToken ct = default)
        => Task.FromResult((true, (string?)null));
}
