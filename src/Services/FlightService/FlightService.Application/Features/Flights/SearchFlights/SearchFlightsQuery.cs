
namespace FlightService.Application.Features.Flights.SearchFlights;

public record SearchFlightsQuery( 
    string? Origin,
    string? Destination,
    DateTime? DepartureDate,
    int? MinSeats,
    string? SeatClass
    ) : IQuery<List<SearchFlightDto>>;

