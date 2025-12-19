using Azure.Core;
using FlightService.Application.Features.Flights.SearchFlights;
using FlightService.Infrastructure.Data;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FlightService.Infrastructure.Persistence.Repositories;

public class FlightRepository : IFlightRepository
{

    private readonly FlightDbContext _context;

    public FlightRepository(FlightDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Flight flight, CancellationToken cancellationToken)
    {
        //TODO: must check add and return excetion or appropriate message
         var addedRes = await _context.Flights.AddAsync(flight, cancellationToken);
        var ee = await _context.SaveChangesAsync();
    }

    public async Task<Flight?> GetByIdAsync(Guid id, bool track = true, CancellationToken ct = default)
    {
        IQueryable<Flight> query = _context.Flights;
        if (!track) query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(f => f.Id == id, ct);
    }

    public async Task<List<SearchFlightDto>> SearchAsync(SearchFlightsQuery request, CancellationToken cancellationToken)
    {

        var query = _context.Flights.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Origin))
            query = query.Where(f => f.Origin.Code == request.Origin);

        if (!string.IsNullOrWhiteSpace(request.Destination))
            query = query.Where(f => f.Destination.Code == request.Destination);

        if (request.DepartureDate.HasValue)
            query = query.Where(f => f.DepartureTime.Date == request.DepartureDate.Value.Date);

        if (request.MinSeats.HasValue)
            query = query.Where(f => f.AvailableSeats >= request.MinSeats.Value);

        if (!string.IsNullOrWhiteSpace(request.SeatClass))
            query = query.Where(f => f.SeatClass.ToString() == request.SeatClass);
        var rr = await query.AsNoTracking().ToListAsync();
        return await query
            .AsNoTracking()
            .ProjectToType<SearchFlightDto>(TypeAdapterConfig.GlobalSettings) 
            .ToListAsync(cancellationToken);
    }
}
