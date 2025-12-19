
using BuildingBlocks.Contracts.Flights;
using Carter;
using FlightService.Application.Features.Reservations.Cancel;
using MediatR;

namespace FlightService.API.Features.Reservations.Cancel;

public sealed class CancelFlightEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("v1/reservations/flights/cancel", async (UnifiedCancelRequestDto body, ISender sender, CancellationToken ct)
            => Results.Ok(await sender.Send(new CancelFlightCommand(body.ReservationReference, body.ProviderCode), ct)))
           .WithTags("Reservations");
    }
}