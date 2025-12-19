using FlightService.Domain.Entities;
using Mapster;

namespace FlightService.Application.Features.Flights.SearchFlights
{
    public class SearchFlightDtoMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.ForType<Flight, SearchFlightDto>()
              .Map(dest => dest.Origin, src => src.Origin.Code)
              .Map(dest => dest.Destination, src => src.Destination.Code)
              .Map(dest => dest.FlightNumber, src => src.FlightNumber.Value)
              .Map(dest => dest.PriceAmount, src => src.Price.Amount)
              .Map(dest => dest.Currency, src => src.Price.Currency)
              .Map(dest => dest.SeatClass, src => src.SeatClass.ToString());
        }
    }
}
