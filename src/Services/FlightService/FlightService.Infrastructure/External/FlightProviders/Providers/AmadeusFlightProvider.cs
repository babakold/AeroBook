using FlightService.Application.Interfaces.External.Providers.Contracts;
using System.Net.Http.Json;

namespace FlightService.Infrastructure.External.FlightProviders.Providers;

public class AmadeusFlightProvider(HttpClient http) : IFlightProvider
{
    public string ProviderCode => "Amadeus";
    
    public async Task<IEnumerable<SearchFlightDto>> SearchAsync(SearchFlightsQuery q)
    {
        // call Amadeus API, map to FlightDto…
        return new List<SearchFlightDto>();
    }

    
    public async Task<ProviderReserveResponse> ReserveAsync(ProviderReserveRequest request, CancellationToken ct = default)
    {
        var payload = new
        {
            offerId = request.OfferId,
            pax = request.Passengers.Select(p => new {
                firstName = p.FirstName,
                lastName = p.LastName,
                gender = p.Gender,
                birthDate = p.BirthDate.ToString("yyyy-MM-dd")
            }),
            contact = new { email = request.Contact.Email, phone = request.Contact.Phone },
            paymentToken = request.PaymentToken
        };

        using var msg = new HttpRequestMessage(HttpMethod.Post, "v1/flight/reservations")
        { Content = JsonContent.Create(payload) };

        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
            msg.Headers.TryAddWithoutValidation("Idempotency-Key", request.IdempotencyKey);

        var resp = await http.SendAsync(msg, ct);
        resp.EnsureSuccessStatusCode();

        var dto = await resp.Content.ReadFromJsonAsync<ReserveDto>(cancellationToken: ct)
                    ?? throw new InvalidOperationException("Empty provider response.");

        return new ProviderReserveResponse(dto.reservationId, dto.confirmationCode, DateTime.UtcNow,
            new Dictionary<string, string> { ["pnr"] = dto.pnr, ["status"] = dto.status });
    }

    public async Task<ProviderConfirmResult> ConfirmReservationAsync(
        string reservationReference,
        CancellationToken ct = default)
    {
        // TODO: call provider API to confirm the order/PNR.

        // Fake response for now:
        var confirmationCode = $"PNR-{reservationReference}";
        var confirmedAt = DateTime.UtcNow;

        return new ProviderConfirmResult(
            ProviderCode,
            reservationReference,
            confirmationCode,
            confirmedAt,
            "Confirmed");
    }

    public Task<ProviderCancelResult> CancelReservationAsync(string reservationReference, CancellationToken ct = default)
    {
        // TODO: call provider API to cancel by reservationReference (PNR/order id).

        return Task.FromResult(new ProviderCancelResult(
            ProviderCode,
            reservationReference,
            DateTime.UtcNow,
            "Cancelled"));
    }


    private sealed record ReserveDto(string reservationId, string confirmationCode, string pnr, string status);
    
}
