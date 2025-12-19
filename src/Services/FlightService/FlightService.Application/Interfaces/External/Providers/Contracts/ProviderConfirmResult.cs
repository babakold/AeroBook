namespace FlightService.Application.Interfaces.External.Providers.Contracts;

public sealed record ProviderConfirmResult(
    string ProviderCode,
    string ReservationReference,
    string ConfirmationCode,
    DateTime ConfirmedAtUtc,
    string? ProviderMessage = null);