using BookingService.Application.Features.Reservations.ReserveFlight;
using BuildingBlocks.Contracts.Flights;

namespace BookingService.API.Features.Reservations.ReserveFlight;

public sealed class CreateReservationAndReserveFlightEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("v1/bookings/reservations/flights", async (
            CreateReservationAndReserveFlightHttpRequest body,
            ISender sender,
            CancellationToken ct) =>
        {
            var cmd = new CreateReservationAndReserveFlightCommand(
                ReservationId: body.ReservationId,
                Reserve: body.Reserve,
                SearchResultId: body.SearchResultId
            );

            var result = await sender.Send(cmd, ct);
            return Results.Ok(result);
        })
        .WithTags("Bookings")
        .WithName("CreateReservationAndReserveFlight")
        .Produces<CreateReservationAndReserveFlightResult>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Create a reservation and hold a flight (internal or provider).");
    }
}

public sealed record CreateReservationAndReserveFlightHttpRequest(
    Guid? ReservationId,
    UnifiedReserveRequestDto Reserve,
    string? SearchResultId
);