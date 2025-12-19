

using FlightService.Application.Interfaces.Persistence;
using FlightService.Domain.Exceptions;

namespace FlightService.Application.Features.Flights.ReserveSeats;

public class ReserveSeatsHandler(
    IFlightRepository flights,
    IUnitOfWork uow,
    IMediator mediator)
    : IRequestHandler<ReserveSeatsCommand, ReserveSeatsResultDto>
{
    public async Task<ReserveSeatsResultDto> Handle(ReserveSeatsCommand request, CancellationToken cancellationToken)
    {

        var flight = await flights.GetByIdAsync(request.FlightId, track: true, cancellationToken)
                     ?? throw new NotFoundException("Flight", request.FlightId);

        flight.ReserveSeats(request.Seats);

       await uow.SaveChangesAsync(cancellationToken);

        return new ReserveSeatsResultDto(
            flight.Id,
            request.Seats,
            flight.AvailableSeats,
            DateTime.UtcNow
        );

    }
}
