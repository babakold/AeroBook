
using BuildingBlocks.Contracts.Flights;
using Carter;
using FlightService.Application.Features.Reservations.Confirm;
using MediatR;

namespace FlightService.API.Features.Reservations.Confirm;

public sealed class ConfirmFlightEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("v1/reservations/flights/confirm", async (UnifiedConfirmRequestDto body, ISender sender, CancellationToken ct)
            => Results.Ok(await sender.Send(new ConfirmFlightCommand(body.ReservationReference, body.ProviderCode), ct)))
           .WithTags("Reservations");
    }
}