using BookingService.Application.Interfaces.Persistence.ReadModels;
using BookingService.Domain.Search;
using BookingService.Infrastructure.Configuration;
using BookingService.Infrastructure.Persistence.Mongo.ReadModels;
using Mapster;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace BookingService.Infrastructure.Persistence.Mongo.Repositories;

public class SearchResultMongoRepository : ISearchResultRepository
{
    private readonly IMongoCollection<FlightSearchResultMongo> _collection;

    public SearchResultMongoRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<FlightSearchResultMongo>("flightSearchResults");
    }
    public async Task<string> SaveAsync(FlightSearchResult result, CancellationToken cancellationToken = default)
    {
        var mongoResult = result.Adapt<FlightSearchResultMongo>(); // with Mapster
        await _collection.InsertOneAsync(mongoResult, cancellationToken: cancellationToken);

        var searchId = mongoResult.Id.ToString();

        return searchId;
    }

    public async Task<List<FlightSearchResult>> GetAsync(string origin, string destination, DateTime departureDate)
    {
        var res = await _collection
            .Find(x => x.Origin == origin && x.Destination == destination && x.DepartureDate.Date == departureDate.Date)
            .ToListAsync();
        return null;
    }
}
