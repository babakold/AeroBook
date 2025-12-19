using BuildingBlocks.Contracts.Events.Payments;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using NotificationService.API.Data;
using NotificationService.API.Models;
using NotificationService.API.Services.Interfaces;

namespace NotificationService.API.Consumers;

public sealed class PaymentFailedConsumer(
    NotifyDbContext db, IEmailSender email, ILogger<PaymentFailedConsumer> log) : IConsumer<PaymentFailedEvent>
{
    public async Task Consume(ConsumeContext<PaymentFailedEvent> ctx)
    {
        if (await db.ProcessedMessages.AnyAsync(x => x.Id == ctx.MessageId, ctx.CancellationToken)) return;

        var m = ctx.Message;
        var subject = $"Payment failed for reservation #{m.ReservationId}";
        var body = $"""
            <h3>Payment failed</h3>
            <p>Amount: {m.Amount} {m.Currency}</p>
            <p>Reason: {m.Reason}</p>
            """;
        await email.SendAsync(m.CustomerEmail, subject, body, ctx.CancellationToken);

        db.ProcessedMessages.Add(new ProcessedMessage
        {
            Id = ctx.MessageId ?? Guid.NewGuid(),
            MessageType = nameof(PaymentFailedEvent),
            ProcessedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ctx.CancellationToken);

        log.LogInformation("Sent payment failure email for reservation {ReservationId}", m.ReservationId);
    }
}