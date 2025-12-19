using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Domain.Search;

public class FlightSearchResult
{
    public string Origin { get; set; } = default!;
    public string Destination { get; set; } = default!;
    public DateTime? DepartureDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<FlightInfo> Flights { get; set; } = new();
}

public class FlightInfo
{
    public Guid FlightId { get; set; }
    public string Airline { get; set; } = default!;
    public string FlightNumber { get; set; } = default!;
    public decimal Price { get; set; }
    public string Currency { get; set; } = default!;
}