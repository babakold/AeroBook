using BuildingBlocks.Contracts.Payments;

namespace BookingService.Application.Features.Reservations.Payment;

public sealed record CreatePaymentForReservationCommand(
    Guid ReservationId,
    decimal Amount,
    string Currency,
    string PaymentMethodToken,
    string? IdempotencyKey
) : ICommand<CreatePaymentResponseDto>;
