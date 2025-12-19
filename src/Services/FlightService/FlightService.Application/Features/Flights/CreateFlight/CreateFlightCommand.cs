
namespace FlightService.Application.Features.Flights.CreateFlight;

public record CreateFlightCommand(
    string Airline,
    string FlightNumber,
    string Origin,
    string Destination,
    DateTime DepartureTime,
    DateTime ArrivalTime,
    int AvailableSeats,
    string SeatClass,
    decimal Price,
    string Currency
) : ICommand<Guid>;