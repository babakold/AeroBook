using BookingService.Application.Interfaces.Persistence.ReadModels;
using BookingService.Infrastructure.Persistence.Mongo.ReadModels;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Infrastructure.Persistence.Mongo.Repositories;

public sealed class FlightSearchReadRepository : IFlightSearchReadRepository
{
    private readonly IMongoCollection<FlightSearchResultMongo> _collection;

    public FlightSearchReadRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<FlightSearchResultMongo>("flightSearchResults");
    }

    public async Task<SearchFlightDto?> GetInternalAsync(string searchResultId, Guid flightId, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(searchResultId, out var oid)) return null;

        // Fetch one doc and pick the matched flight
        var doc = await _collection
            .Find(x => x.Id == oid && x.Flights.Any(f => f.FlightId == flightId))
            .FirstOrDefaultAsync(ct);

        var f = doc?.Flights.FirstOrDefault(x => x.FlightId == flightId);
        if (f is null) return null;

        // Fallbacks if per-item fields are missing
        var origin = f.Origin ?? doc!.Origin;
        var destination = f.Destination ?? doc!.Destination;
        var dep = f.DepartureTime ?? doc!.DepartureDate;
        var arr = f.ArrivalTime ?? dep; // if you don’t have it yet

        return new SearchFlightDto(
            Id: f.FlightId!.Value,
            Airline: f.Airline,
            FlightNumber: f.FlightNumber,
            Origin: origin,
            Destination: destination,
            DepartureTime: dep,
            ArrivalTime: arr,
            PriceAmount: f.Price,
            Currency: f.Currency,
            AvailableSeats: f.AvailableSeats,
            SeatClass: f.SeatClass
        );
    }

    public async Task<SearchFlightDto?> GetProviderAsync(string searchResultId, string providerCode, string offerId, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(searchResultId, out var oid)) return null;

        var doc = await _collection
            .Find(x => x.Id == oid && x.Flights.Any(f => f.ProviderCode == providerCode && f.OfferId == offerId))
            .FirstOrDefaultAsync(ct);

        var f = doc?.Flights.FirstOrDefault(x => x.ProviderCode == providerCode && x.OfferId == offerId);
        if (f is null) return null;

        var origin = f.Origin ?? doc!.Origin;
        var destination = f.Destination ?? doc!.Destination;
        var dep = f.DepartureTime ?? doc!.DepartureDate;
        var arr = f.ArrivalTime ?? dep;

        return new SearchFlightDto(
        
            Id: f.FlightId!.Value,
            Airline: f.Airline,
            FlightNumber: f.FlightNumber,
            Origin: origin,
            Destination: destination,
            DepartureTime: dep,
            ArrivalTime: arr,
            PriceAmount: f.Price,
            Currency: f.Currency,
            SeatClass: f.SeatClass,
            AvailableSeats: f.AvailableSeats
            );
    }
}
