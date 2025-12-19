namespace PaymentService.Api.Services.Interfaces;

public interface IPaymentGateway
{
    // Return (ok, providerPaymentId, error)
    Task<(bool ok, string? providerPaymentId, string? error)> ChargeAsync(
        decimal amount, string currency, string paymentMethodToken, string idempotencyKey, CancellationToken ct = default);

    Task<(bool ok, string? error)> RefundAsync(
        string providerPaymentId, decimal amount, string currency, CancellationToken ct = default);
}
