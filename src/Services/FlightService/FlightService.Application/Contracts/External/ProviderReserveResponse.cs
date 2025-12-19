namespace FlightService.Application.Contracts.External;

public sealed record ProviderReserveResponse(
    string ReservationId,
    string ConfirmationCode,
    DateTime CreatedAtUtc,
    IDictionary<string, string>? Metadata = null);