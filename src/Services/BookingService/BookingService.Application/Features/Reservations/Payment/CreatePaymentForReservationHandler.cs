using BookingService.Application.Features.Reservations.CancelReservation;
using BookingService.Application.Features.Reservations.ConfirmReservation;
using BookingService.Application.Interfaces.External.Payment;
using BookingService.Application.Interfaces.Persistence;
using BuildingBlocks.Contracts.Payments;
using BuildingBlocks.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Features.Reservations.Payment;

public sealed class CreatePaymentForReservationHandler(
    IReservationRepository reservations,
    IPaymentServiceClient payments,
    IUnitOfWork uow,
    ISender sender
) : IRequestHandler<CreatePaymentForReservationCommand, CreatePaymentResponseDto>
{
    public async Task<CreatePaymentResponseDto> Handle(CreatePaymentForReservationCommand req, CancellationToken ct)
    {
        var reservation = await reservations.GetByIdAsync(req.ReservationId, track: true, ct)
                           ?? throw new NotFoundException("Reservation", req.ReservationId);

        if (reservation.IsPaid)
            return new CreatePaymentResponseDto(reservation.PaymentId!.Value, PaymentStatus.Captured, reservation.PaymentProviderId, reservation.PaidAtUtc!.Value);

        var idem = string.IsNullOrWhiteSpace(req.IdempotencyKey) ? req.ReservationId.ToString() : req.IdempotencyKey;

        var paymentResp = await payments.CreatePaymentAsync(
            new CreatePaymentRequestDto(
                ReservationId: req.ReservationId,
                Amount: req.Amount,
                Currency: req.Currency,
                PaymentMethodToken: req.PaymentMethodToken,
                IdempotencyKey: idem
            ), ct);

        if (paymentResp.Status == PaymentStatus.Captured)
        {
            //reservation.MarkPaymentCaptured(paymentResp.PaymentId, paymentResp.ProviderPaymentId ?? "N/A", DateTime.UtcNow);
            //await uow.SaveChangesAsync(ct);
            await sender.Send(new ConfirmReservationCommand(req.ReservationId), ct);
        }
        else
        {
            //reservation.MarkPaymentFailed();
            //await uow.SaveChangesAsync(ct);
            await sender.Send(new CancelReservationCommand(req.ReservationId), ct);
        }

        return paymentResp;
    }
}
