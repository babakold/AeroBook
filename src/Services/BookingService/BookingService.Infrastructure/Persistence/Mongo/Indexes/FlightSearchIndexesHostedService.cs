using BookingService.Infrastructure.Persistence.Mongo.ReadModels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Infrastructure.Persistence.Mongo.Indexes;

public sealed class FlightSearchIndexesHostedService : IHostedService
{
    private readonly IMongoCollection<FlightSearchResultMongo> _collection;
    private readonly ILogger<FlightSearchIndexesHostedService> _logger;

    public FlightSearchIndexesHostedService(IMongoDatabase db, ILogger<FlightSearchIndexesHostedService> logger)
    {
        _collection = db.GetCollection<FlightSearchResultMongo>("flightSearchResults");
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken ct)
    {
        var models = new List<CreateIndexModel<FlightSearchResultMongo>>
        {
            // Top-level search (Origin, Destination, Date)
            new(
                Builders<FlightSearchResultMongo>.IndexKeys
                    .Ascending(x => x.Origin)
                    .Ascending(x => x.Destination)
                    .Ascending(x => x.DepartureDate),
                new CreateIndexOptions { Name = "ix_search_od_date" }),

            // Internal offers lookup by FlightId
            new(
                Builders<FlightSearchResultMongo>.IndexKeys
                    .Ascending("Flights.FlightId"),
                new CreateIndexOptions { Name = "ix_flights_flightId" }),

            // Provider offers lookup by (ProviderCode, OfferId)
            new(
                Builders<FlightSearchResultMongo>.IndexKeys
                    .Ascending("Flights.ProviderCode")
                    .Ascending("Flights.OfferId"),
                new CreateIndexOptions { Name = "ix_flights_provider_offer" }),

            // Optional: TTL to auto-expire old search docs (adjust duration)
            new(
                Builders<FlightSearchResultMongo>.IndexKeys
                    .Ascending(x => x.CreatedAt),
                new CreateIndexOptions { Name = "ix_createdAt_ttl", ExpireAfter = System.TimeSpan.FromDays(2) })
        };

        await _collection.Indexes.CreateManyAsync(models, ct);
        _logger.LogInformation("Mongo indexes ensured for 'flight_search_results'.");
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}