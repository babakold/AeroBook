
namespace FlightService.Application.Features.Flights.ReserveSeats;

public record ReserveSeatsCommand(Guid FlightId, int Seats) : ICommand<ReserveSeatsResultDto>;
