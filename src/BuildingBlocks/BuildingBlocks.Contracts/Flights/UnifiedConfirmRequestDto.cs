
namespace BuildingBlocks.Contracts.Flights;

public sealed record UnifiedConfirmRequestDto(
    string ReservationReference,     // internal: FlightReservation.Id.ToString(); provider: provider reservation ref
    string? ProviderCode             // null for internal
);
