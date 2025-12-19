namespace FlightService.Application.Contracts.External;

public sealed record ProviderReserveRequest(
    string OfferId,
    IReadOnlyList<PassengerDto> Passengers,
    ContactInfoDto Contact,
    string? PaymentToken,
    string? IdempotencyKey);
