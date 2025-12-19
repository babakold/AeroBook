
namespace BookingService.Application.Features.Reservations.CancelReservation;

public sealed record CancelReservationCommand(Guid ReservationId) : IRequest;
