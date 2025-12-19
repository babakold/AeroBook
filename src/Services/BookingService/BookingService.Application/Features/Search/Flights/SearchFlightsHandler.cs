using BookingService.Application.Interfaces.External.Flight;
using BookingService.Application.Interfaces.Persistence.ReadModels;
using BookingService.Domain.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Features.Search.Flights;

public class SearchFlightsHandler(
    IFlightServiceClient flightServiceClient,
    ISearchResultRepository searchResultRepository) 
    : IRequestHandler<SearchFlightsQuery, SearchFlightsResponseDto>
{
    public async Task<SearchFlightsResponseDto> Handle(SearchFlightsQuery request, CancellationToken cancellationToken)
    {
        var flights = await flightServiceClient.SearchFlightsAsync(request.Origin, request.Destination);
        var result = new FlightSearchResult
        {
            Origin = request.Origin,
            Destination = request.Destination,
            DepartureDate = request.DepartureDate,
            CreatedAt = DateTime.UtcNow,
            Flights = flights.Select(f => new FlightInfo
            {
                FlightId = f.Id,
                Airline = f.Airline,
                FlightNumber = f.FlightNumber,
                Price = f.PriceAmount,
                Currency = f.Currency
            }).ToList()
        };

        var searchId = await searchResultRepository.SaveAsync(result, cancellationToken);

        return new SearchFlightsResponseDto(
                SearchResultId: searchId,
                Flights: flights
        );
    }
}
