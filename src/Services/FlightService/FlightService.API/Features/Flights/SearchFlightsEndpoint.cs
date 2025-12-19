using BuildingBlocks.Contracts.Flights;
using Carter;
using FlightService.Application.Features.Flights.SearchFlights;
using MediatR;

namespace FlightService.API.Features.Flights;

public class SearchFlightsEndpoint : CarterModule
{

    public SearchFlightsEndpoint() : base("/Flights")
    {
        
    }

    public override void AddRoutes(IEndpointRouteBuilder app)
    {

        app.MapGet("/search", async(
            [AsParameters] SearchFlightsQuery query, 
            ISender sender) =>
        {

            var searchResult = await sender.Send(query);

            return Results.Ok(searchResult);
        })
        .WithName("SearchFlights")
        .WithTags("Flights")
        .Produces<List<SearchFlightDto>>(StatusCodes.Status200OK);

    }
}
