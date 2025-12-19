
using BookingService.Application.Interfaces.External.Flight;
using BuildingBlocks.Contracts.Payments;
using static System.Net.WebRequestMethods;

namespace BookingService.Infrastructure.External.Flight;

public class FlightServiceClient : IFlightServiceClient
{

    private readonly HttpClient _httpClient;

    public FlightServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SearchFlightDto>> SearchFlightsAsync(string? origin, string? destination)
    {
        var queryParams = new Dictionary<string, string>();

        if (!string.IsNullOrWhiteSpace(origin))
            queryParams["origin"] = origin;

        if (!string.IsNullOrWhiteSpace(destination))
            queryParams["destination"] = destination;

        var queryString = string.Join("&", queryParams.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));
        var endpoint = $"flights/search?{queryString}";

        var response = await _httpClient.GetAsync(endpoint);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<List<SearchFlightDto>>();
        return result ?? new List<SearchFlightDto>();

    }

    public async Task<UnifiedReserveResultDto> ReserveAsync(
        UnifiedReserveRequestDto request,
        CancellationToken ct = default)
    {
        using var msg = new HttpRequestMessage(HttpMethod.Post, "reservations/flights")
        { Content = JsonContent.Create(request) };

        // Optional idempotency
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
            msg.Headers.TryAddWithoutValidation("Idempotency-Key", request.IdempotencyKey);

        using var resp = await _httpClient.SendAsync(msg, ct);
        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException(
                $"FlightService {resp.StatusCode} calling reservations/flights: {body}",
                null, resp.StatusCode);
        }

        var dto = await resp.Content.ReadFromJsonAsync<UnifiedReserveResultDto>(cancellationToken: ct);
        return dto ?? throw new InvalidOperationException("Empty response from FlightService.");
    }

    public Task<UnifiedConfirmResponseDto> ConfirmAsync(UnifiedConfirmRequestDto req, CancellationToken ct = default)
       => _httpClient.PostAsJsonAsync("/v1/reservations/flights/confirm", req, ct)
              .Result.EnsureSuccess().Content.ReadFromJsonAsync<UnifiedConfirmResponseDto>(cancellationToken: ct)!;

    public Task<UnifiedCancelResponseDto> CancelAsync(UnifiedCancelRequestDto req, CancellationToken ct = default)
        => _httpClient.PostAsJsonAsync("/v1/reservations/flights/cancel", req, ct)
               .Result.EnsureSuccess().Content.ReadFromJsonAsync<UnifiedCancelResponseDto>(cancellationToken: ct)!;

}

file static class HttpResponseMessageExtensions
{
    public static HttpResponseMessage EnsureSuccess(this HttpResponseMessage r)
    {
        r.EnsureSuccessStatusCode(); 
        return r;
    }
}
