
namespace FlightService.Application.Features.Reservations.Confirm;

public sealed record ConfirmFlightCommand(string ReservationReference, string? ProviderCode)
    : ICommand<UnifiedConfirmResponseDto>;