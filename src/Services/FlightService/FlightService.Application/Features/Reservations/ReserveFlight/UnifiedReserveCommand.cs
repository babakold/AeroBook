namespace FlightService.Application.Features.Reservations.ReserveFlight;

public sealed record UnifiedReserveCommand(
    Guid? FlightId,
    int? Seats,
    string? RowVersion,
    string? ProviderCode,
    string? OfferId,
    IReadOnlyList<PassengerDto>? Passengers,
    ContactInfoDto? Contact,
    string? PaymentToken,
    string? IdempotencyKey,
    string? ExternalBookingId
) : ICommand<UnifiedReserveResultDto>;
