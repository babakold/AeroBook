using BookingService.Application.Features.Reservations.ConfirmReservation;
using BuildingBlocks.Contracts.Events.Payments;
using MassTransit;
using MediatR;

namespace BookingService.Infrastructure.Messaging.Consumers;

public sealed class PaymentSucceededConsumer(ISender sender) : IConsumer<PaymentSucceededEvent>
{
    public Task Consume(ConsumeContext<PaymentSucceededEvent> ctx) =>
        sender.Send(new ConfirmReservationCommand(ctx.Message.ReservationId), ctx.CancellationToken);
}