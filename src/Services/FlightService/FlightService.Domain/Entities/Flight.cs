


namespace FlightService.Domain.Entities;

public class Flight : Aggregate<Guid>
{
    public FlightNumber FlightNumber { get; private set; }
    public string Airline { get; private set; }
    public Airport Origin { get; private set; }
    public Airport Destination { get; private set; }
    public DateTime DepartureTime { get; private set; }
    public DateTime ArrivalTime { get; private set; }
    public int AvailableSeats { get; private set; }
    public SeatClass SeatClass { get; private set; }
    public Money Price { get; private set; }

    // EF concurrency
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>(); 

    private Flight() { } // for EF

    public Flight(
      string airline,
      FlightNumber flightNumber,
      Airport origin,
      Airport destination,
      DateTime departure,
      DateTime arrival,
      int seats,
      SeatClass seatClass,
      Money price)
    {
        Id = Guid.NewGuid();
        Airline = airline;
        FlightNumber = flightNumber;
        Origin = origin;
        Destination = destination;
        DepartureTime = departure;
        ArrivalTime = arrival;
        AvailableSeats = seats;
        SeatClass = seatClass;
        Price = price;
    }

    public void HoldSeats(int seats)
    {
        if (seats <= 0) throw new DomainException("Seats must be greater than zero.");
        if (AvailableSeats < seats) throw new DomainException("Not enough seats available.");
        AvailableSeats -= seats;
        // AddDomainEvent(new FlightSeatsHeldEvent(Id, seats, DateTime.UtcNow));
    }

    public void ReleaseSeats(int seats)
    {
        if (seats <= 0) return;
        AvailableSeats += seats;
    }

    public void ReserveSeats(int count)
    {
        if(count < 0) 
            throw new DomainException("Seat must be > 0");

        if (AvailableSeats < count)
            throw new DomainException("Not enough seats available.");

        AvailableSeats -= count;

        AddDomainEvent(new FlightSeatsReservedEvent(Id, count));

    }
}
