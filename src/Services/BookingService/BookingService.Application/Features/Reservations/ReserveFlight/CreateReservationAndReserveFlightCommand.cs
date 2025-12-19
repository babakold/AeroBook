namespace BookingService.Application.Features.Reservations.ReserveFlight;

public sealed record CreateReservationAndReserveFlightCommand(
    Guid? ReservationId,                          // if null => create new reservation
    UnifiedReserveRequestDto Reserve,             // shared inter-service request
     string? SearchResultId
) : ICommand<CreateReservationAndReserveFlightResult>;

public sealed record CreateReservationAndReserveFlightResult(
    Guid ReservationId,
    Guid ReservedFlightId,
    string Mode,             // "Internal" | "Provider"
    string ProviderCode,     // "FlightService" or external code
    string ReservationRef,   // returned by FlightService (reservation id/hold id)
    string ConfirmationCode
);