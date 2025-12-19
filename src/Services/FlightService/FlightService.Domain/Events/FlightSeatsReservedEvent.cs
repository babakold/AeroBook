namespace FlightService.Domain.Events;

public sealed record FlightSeatsReservedEvent(Guid FlightId, int Seats) : IDomainEvent
{
    public DateTime OccurredOn => DateTime.UtcNow;

    public string EventType => throw new NotImplementedException();

    public Guid EventId => throw new NotImplementedException();
}
