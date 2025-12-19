using BuildingBlocks.Contracts.Flights;
using Carter;
using FlightService.Application.Features.Reservations.ReserveFlight;
using MediatR;

namespace FlightService.API.Features.Reservations.ReserveFlight;

public sealed class UnifiedReserveFlightEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("reservations")
                       .WithTags("Reservations");

        group.MapPost("flights", async (
            UnifiedReserveRequestDto body,
            ISender sender,
            CancellationToken ct) =>
        {
            // Map HTTP request -> Application command
            var cmd = new UnifiedReserveCommand(
                FlightId: body.FlightId,
                Seats: body.Seats,
                RowVersion: body.RowVersion,
                ProviderCode: body.ProviderCode,
                OfferId: body.OfferId,
                Passengers: body.Passengers,
                Contact: body.Contact,
                PaymentToken: body.PaymentToken,
                IdempotencyKey: body.IdempotencyKey,
                ExternalBookingId: body.ExternalBookingId
            );

            var result = await sender.Send(cmd, ct);
            return Results.Ok(result);
        })
        .WithName("UnifiedReserveFlight")
        .Produces<UnifiedReserveResultDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Reserve a flight (internal or provider)")
        .WithDescription("If ProviderCode/OfferId are supplied, reserves via provider; otherwise reserves seats on an internal flight.");
    }
}