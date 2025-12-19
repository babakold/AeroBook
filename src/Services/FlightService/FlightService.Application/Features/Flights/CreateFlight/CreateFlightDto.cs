using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightService.Application.Features.Flights.CreateFlight;

public record CreateFlightDto(
    string Airline,
    string FlightNumber,
    string Origin,
    string Destination,
    DateTime DepartureTime,
    DateTime ArrivalTime,
    decimal Price,
    string Currency,
    int AvailableSeats,
    string SeatClass
);
