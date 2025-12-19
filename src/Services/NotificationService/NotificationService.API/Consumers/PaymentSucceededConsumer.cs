using BuildingBlocks.Contracts.Events.Payments;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using NotificationService.API.Data;
using NotificationService.API.Models;
using NotificationService.API.Services.Interfaces;

namespace NotificationService.API.Consumers;

public sealed class PaymentSucceededConsumer(
    NotifyDbContext db, IEmailSender email, ILogger<PaymentSucceededConsumer> log) : IConsumer<PaymentSucceededEvent>
{
    public async Task Consume(ConsumeContext<PaymentSucceededEvent> ctx)
    {
        if (await db.ProcessedMessages.AnyAsync(x => x.Id == ctx.MessageId, ctx.CancellationToken)) return;

        var m = ctx.Message;
        var subject = $"Payment received for reservation #{m.ReservationId}";
        var body = $"""
            <h3>Payment captured</h3>
            <p>Amount: {m.Amount} {m.Currency}</p>
            <p>Provider ref: {m.ProviderPaymentId}</p>
            """;
        await email.SendAsync(m.CustomerEmail, subject, body, ctx.CancellationToken);

        db.ProcessedMessages.Add(new ProcessedMessage
        {
            Id = ctx.MessageId ?? Guid.NewGuid(),
            MessageType = nameof(PaymentSucceededEvent),
            ProcessedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ctx.CancellationToken);

        log.LogInformation("Sent payment success email for reservation {ReservationId}", m.ReservationId);
    }
}