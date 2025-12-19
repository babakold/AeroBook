using BookingService.Application.Features.Reservations.CancelReservation;
using BuildingBlocks.Contracts.Events.Payments;
using MassTransit;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Infrastructure.Messaging.Consumers;

public sealed class PaymentFailedConsumer(ISender sender) : IConsumer<PaymentFailedEvent>
{
    public Task Consume(ConsumeContext<PaymentFailedEvent> ctx) =>
        sender.Send(new CancelReservationCommand(ctx.Message.ReservationId), ctx.CancellationToken);
}