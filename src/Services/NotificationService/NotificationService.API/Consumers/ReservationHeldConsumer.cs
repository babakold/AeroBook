using BuildingBlocks.Contracts.Events.Flights;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using NotificationService.API.Data;
using NotificationService.API.Models;
using NotificationService.API.Services.Interfaces;

namespace NotificationService.API.Consumers;

public sealed class ReservationHeldConsumer(
    NotifyDbContext db, IEmailSender email, ILogger<ReservationHeldConsumer> log) : IConsumer<ReservationHeldEvent>
{
    public async Task Consume(ConsumeContext<ReservationHeldEvent> ctx)
    {
        // Idempotency
        if (await db.ProcessedMessages.AnyAsync(x => x.Id == ctx.MessageId, ctx.CancellationToken)) return;

        var m = ctx.Message;
        var subject = $"Your reservation hold #{m.ReservationId}";
        var body = $"""
            <h3>Hold created</h3>
            <p>Hi {m.CustomerName}, your hold has been created.</p>
            <ul>
              <li>Route: {m.Origin} → {m.Destination}</li>
              <li>Departure: {m.DepartureUtc:u}</li>
              <li>Price: {m.Price} {m.Currency}</li>
            </ul>
            """;
        await email.SendAsync(m.CustomerEmail, subject, body, ctx.CancellationToken);

        db.ProcessedMessages.Add(new ProcessedMessage
        {
            Id = ctx.MessageId ?? Guid.NewGuid(),
            MessageType = nameof(ReservationHeldEvent),
            ProcessedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ctx.CancellationToken);

        log.LogInformation("Sent hold notification for {ReservationId}", m.ReservationId);
    }
}