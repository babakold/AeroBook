
namespace BuildingBlocks.Contracts.Events.Flights;

public sealed record ReservationHeldEvent(
    Guid ReservationId,
    string CustomerEmail,
    string CustomerName,
    string Origin, string Destination,
    DateTime DepartureUtc,
    decimal Price, string Currency,
    DateTime OccurredAtUtc);