

namespace FlightService.Application.Features.Reservations.Cancel;

public sealed record CancelFlightCommand(string ReservationReference, string? ProviderCode)
    : ICommand<UnifiedCancelResponseDto>;