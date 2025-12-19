namespace BuildingBlocks.Contracts.Flights;

public record SearchFlightDto(
     Guid Id,
    string Airline,
    string FlightNumber,
    string Origin,
    string Destination,
    DateTime DepartureTime,
    DateTime ArrivalTime,
    decimal PriceAmount,
    string Currency,
    int AvailableSeats = 0,
    string SeatClass = "Economy"
    );
