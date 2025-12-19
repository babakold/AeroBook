namespace BookingService.Application.Features.Search.Flights;

public sealed record SearchFlightsResponseDto(

    string SearchResultId,
    List<SearchFlightDto> Flights

    );
