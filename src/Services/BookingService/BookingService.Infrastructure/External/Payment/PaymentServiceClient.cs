using BookingService.Application.Interfaces.External.Payment;
using BuildingBlocks.Contracts.Payments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Infrastructure.External.Payment;

public sealed class PaymentServiceClient(HttpClient http) : IPaymentServiceClient
{
    public async Task<CreatePaymentResponseDto> CreatePaymentAsync(CreatePaymentRequestDto request, CancellationToken ct = default)
    {
        using var msg = new HttpRequestMessage(HttpMethod.Post, "/v1/payments")
        { Content = JsonContent.Create(request) };

        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
            msg.Headers.TryAddWithoutValidation("Idempotency-Key", request.IdempotencyKey);

        var resp = await http.SendAsync(msg, ct);
        resp.EnsureSuccessStatusCode();
        var dto = await resp.Content.ReadFromJsonAsync<CreatePaymentResponseDto>(cancellationToken: ct);
        return dto ?? throw new InvalidOperationException("Empty payment response");
    }
}