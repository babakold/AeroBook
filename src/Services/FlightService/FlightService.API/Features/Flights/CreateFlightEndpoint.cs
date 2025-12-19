using Carter;
using FlightService.Application.Features.Flights.CreateFlight;
using Mapster;
using MediatR;

namespace FlightService.API.Features.Flights;

public class CreateFlightEndpoint : CarterModule
{

    public CreateFlightEndpoint() : base("/Flights")
    {
        
    }

    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (CreateFlightDto dto, ISender sender) =>
        {

            var command = dto.Adapt<CreateFlightCommand>();
            var id = await sender.Send(command);

            return Results.Created($"Flights/{id}", new {id});
        });
    }
}
