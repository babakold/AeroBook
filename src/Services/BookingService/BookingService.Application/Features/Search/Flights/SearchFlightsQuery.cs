
namespace BookingService.Application.Features.Search.Flights;

public record SearchFlightsQuery(
    string? Origin,
    string? Destination,
    DateTime? DepartureDate,
    DateTime? ReturnDate,
    int? Passengers = 1,
    string? SeatClass = null
) : IQuery<SearchFlightsResponseDto>;
