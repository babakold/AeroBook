
using BookingService.Application.Features.Reservations.Payment;

namespace BookingService.API.Features.Reservations.Payment;

public sealed class CreatePaymentEndpoint : CarterModule
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/v1/bookings/reservations/{reservationId:guid}/payments", async (

            Guid reservationId,
            CreatePaymentHttpRequest body,
            ISender sender,
            HttpRequest http,
            CancellationToken ct) =>
        {
            var idem = http.Headers["Idempotency-Key"].FirstOrDefault() ?? body.IdempotencyKey ?? reservationId.ToString();

            var cmd = new CreatePaymentForReservationCommand(
                reservationId,
                body.Amount,
                body.Currency,
                body.PaymentMethodToken,
                idem
            );

            var result = await sender.Send(cmd, ct);
            return Results.Ok(result);
        })
        .WithName("CreateReservationPayment")
        .WithTags("Reservations");
    }
}

public sealed record CreatePaymentHttpRequest(
    decimal Amount,
    string Currency,
    string PaymentMethodToken,
    string? IdempotencyKey
);
