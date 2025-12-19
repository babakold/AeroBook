

namespace FlightService.Infrastructure.Data;

public class FlightDbContext : DbContext
{

    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<FlightReservation> FlightReservations => Set<FlightReservation>();

    public FlightDbContext(DbContextOptions<FlightDbContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FlightDbContext).Assembly);
    }
}
