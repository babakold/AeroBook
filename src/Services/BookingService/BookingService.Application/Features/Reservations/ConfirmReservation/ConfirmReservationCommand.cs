
namespace BookingService.Application.Features.Reservations.ConfirmReservation;

public sealed record ConfirmReservationCommand(Guid ReservationId) : IRequest;
