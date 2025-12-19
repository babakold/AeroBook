
using FlightService.Domain.Entities;
using FlightService.Domain.Enums;
using FlightService.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightService.Application.Features.Flights.CreateFlight;

public class CreateFlightHandler(IFlightRepository flightRepository) : IRequestHandler<CreateFlightCommand, Guid>
{
    public async Task<Guid> Handle(CreateFlightCommand request, CancellationToken cancellationToken)
    {

        var flight = new Flight(
             request.Airline,
             new FlightNumber(request.FlightNumber),
             new Airport(request.Origin),
             new Airport(request.Destination),
             request.DepartureTime,
             request.ArrivalTime,
             request.AvailableSeats,
             Enum.Parse<SeatClass>(request.SeatClass),
             new Money(request.Price, request.Currency)
         );

        await flightRepository.AddAsync(flight, cancellationToken);
        return flight.Id;
    }
}
