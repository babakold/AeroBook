using BuildingBlocks.Contracts.Events.Payments;
using BuildingBlocks.Contracts.Payments;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using PaymentService.Api.Data;
using PaymentService.Api.Models;
using PaymentService.Api.Services;
using PaymentService.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PaymentDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("PaymentDb"),
        sql => sql.EnableRetryOnFailure()));

builder.Services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();

    // EF Outbox: stores messages atomically with your PaymentDbContext transaction
    x.AddEntityFrameworkOutbox<PaymentDbContext>(o =>
    {
        o.UseSqlServer();   
        o.UseBusOutbox();    
        o.QueryDelay = TimeSpan.FromSeconds(1);
        o.DuplicateDetectionWindow = TimeSpan.FromMinutes(30);
    });

    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"] ?? "localhost", "/", h =>
        {
            h.Username(builder.Configuration["RabbitMQ:User"] ?? "guest");
            h.Password(builder.Configuration["RabbitMQ:Pass"] ?? "guest");
        });

        cfg.ConfigureEndpoints(ctx);
    });
});


builder.Services.AddScoped<IPaymentGateway, FakeGateway>();

var app = builder.Build();

app.MapPost("/v1/payments", async (
    CreatePaymentRequestDto body,
    HttpRequest http,
    PaymentDbContext db,
    IPaymentGateway gateway,
    IPublishEndpoint publish,
    CancellationToken ct) =>
{

    var key = http.Headers["Idempotency-Key"].FirstOrDefault()
              ?? body.IdempotencyKey
              ?? body.ReservationId.ToString();

    var existing = await db.Payments
        .FirstOrDefaultAsync(p => p.ReservationId == body.ReservationId && p.IdempotencyKey == key, ct);
    if (existing is not null)
        return Results.Ok(new CreatePaymentResponseDto(existing.Id, existing.Status, existing.ProviderPaymentId, existing.CreatedAtUtc));

    var now = DateTime.UtcNow;
    var payment = Payment.Create(body.ReservationId, body.Amount, body.Currency, key, now);
    db.Payments.Add(payment);
    await db.SaveChangesAsync(ct); // persist Initiated row

    var (ok, providerId, error) = await gateway.ChargeAsync(body.Amount, body.Currency, body.PaymentMethodToken, key, ct);

    if (ok)
    {
        payment.MarkCaptured(providerId!, DateTime.UtcNow);

        // publish event (captured by outbox)
        await publish.Publish(new PaymentSucceededEvent(
            PaymentId: payment.Id,
            ReservationId: payment.ReservationId,
            Amount: payment.Amount,
            Currency: payment.Currency,
            ProviderPaymentId: providerId!,
            CustomerEmail: "",
            OccurredAtUtc: DateTime.UtcNow
        ), ct);
    }
    else
    {
        payment.MarkFailed(error ?? "Unknown error", DateTime.UtcNow);

        await publish.Publish(new PaymentFailedEvent(
            PaymentId: payment.Id,
            ReservationId: payment.ReservationId,
            Amount: payment.Amount,
            Currency: payment.Currency,
            Reason: payment.FailureReason ?? "Unknown",
            CustomerEmail: "",
            OccurredAtUtc: DateTime.UtcNow
        ), ct);
    }

    await db.SaveChangesAsync(ct);     // commits Payment row + outbox messages

    return Results.Ok(new CreatePaymentResponseDto(payment.Id, payment.Status, payment.ProviderPaymentId, payment.CreatedAtUtc));
})
.WithName("CreatePayment")
.Produces<CreatePaymentResponseDto>(StatusCodes.Status200OK);

app.MapGet("/v1/payments/{id:guid}", async (Guid id, PaymentDbContext db, CancellationToken ct) =>
{
    var p = await db.Payments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
    return p is null
        ? Results.NotFound()
        : Results.Ok(new CreatePaymentResponseDto(p.Id, p.Status, p.ProviderPaymentId, p.CreatedAtUtc));
})
.WithName("GetPayment");


app.Run();
