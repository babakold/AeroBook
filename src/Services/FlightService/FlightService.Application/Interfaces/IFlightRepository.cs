using FlightService.Application.Features.Flights.SearchFlights;
using FlightService.Domain.Entities;

namespace FlightService.Application.Interfaces;

public interface IFlightRepository
{
    Task AddAsync(Flight flight, CancellationToken cancellationToken);
    Task<Flight?> GetByIdAsync(Guid id, bool track = true, CancellationToken ct = default);
    Task<List<SearchFlightDto>> SearchAsync(SearchFlightsQuery request, CancellationToken cancellationToken);
}
