
using BookingService.Application.Features.Search.Flights;

namespace BookingService.API.Features.Search;

public class SearchFlightsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("search/flights", async (
            string? origin,
            string? destination,
            DateTime? departureDate,
            DateTime? returnDate,
            int? passengers,
            string? seatClass,
            ISender sender) =>
        {
            var query = new SearchFlightsQuery(
                origin,
                destination,
                departureDate,
                returnDate,
                passengers,
                seatClass
            );

            var result = await sender.Send(query);
            return Results.Ok(result);
        })
        .WithName("SearchFlights")
        .WithTags("Search");
    }
}