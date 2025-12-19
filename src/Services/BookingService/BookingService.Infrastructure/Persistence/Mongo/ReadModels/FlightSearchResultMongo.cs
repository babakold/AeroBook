using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Infrastructure.Persistence.Mongo.ReadModels;

public sealed class FlightSearchResultMongo
{
    [BsonId] public ObjectId Id { get; set; }

    public string Origin { get; set; } = default!;
    public string Destination { get; set; } = default!;
    public DateTime DepartureDate { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<FlightMongoItem> Flights { get; set; } = new();
}

public sealed class FlightMongoItem
{
    // Internal inventory path:
    [BsonRepresentation(BsonType.String)]
    public Guid? FlightId { get; set; }   // null for provider offers

    // Provider path:
    public string? ProviderCode { get; set; } // e.g., "Amadeus"; null for internal
    public string? OfferId { get; set; }      // provider offer id; null for internal

    // Snapshot (put per-item to avoid coupling to top-level if you later mix routes):
    public string Airline { get; set; } = default!;
    public string FlightNumber { get; set; } = default!;
    public string? Origin { get; set; }        // optional: fallback to parent if null
    public string? Destination { get; set; }   // optional: fallback to parent if null
    public DateTime? DepartureTime { get; set; } // optional: fallback to parent DepartureDate
    public DateTime? ArrivalTime { get; set; }   // populate when available

    public decimal Price { get; set; }
    public string Currency { get; set; } = default!;
    public string SeatClass { get; set; } = default!;
    public int AvailableSeats { get; set; } = default!;

}