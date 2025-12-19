
namespace FlightService.Application.Features.Flights.ReserveSeats;

public record ReserveSeatsResultDto(Guid FlightId, int SeatsReserved, int RemainingSeats, DateTime ReservedAt);
