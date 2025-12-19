
using FlightService.Application.Exceptions;
using FlightService.Application.Interfaces.Persistence;
using System.Data;

namespace FlightService.Infrastructure.Persistence;

public class EfUnitOfWork : IUnitOfWork
{
    private readonly FlightDbContext _db;
    public EfUnitOfWork(FlightDbContext db) => _db = db;

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyException("The flight was modified by another operation.", ex);
        }
    }
}
