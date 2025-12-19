using BookingService.Application.Interfaces.Persistence;
using BookingService.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.Data;

public class BookingDbContext : DbContext, IUnitOfWork
{

    public BookingDbContext(DbContextOptions<BookingDbContext> options): base(options)
    {   
    }

    public DbSet<Reservation> Reservations => Set<Reservation>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    Task<int> IUnitOfWork.SaveChangesAsync(CancellationToken ct) => base.SaveChangesAsync(ct);
}
