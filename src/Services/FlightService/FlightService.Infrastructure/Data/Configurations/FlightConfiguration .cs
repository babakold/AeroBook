

using FlightService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FlightService.Infrastructure.Data.Configurations;

public class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {

        builder.HasKey(f => f.Id);

        builder.Property(f => f.RowVersion)
       .IsRowVersion()
       .IsConcurrencyToken();

        builder.Property(f => f.Airline)
            .HasMaxLength(100)
            .IsRequired();

        var flightNumberConverter = new ValueConverter<FlightNumber, string>(
            
                flightNumber => flightNumber.Value,
                value => new FlightNumber(value)
            );

        builder.Property(f => f.FlightNumber)
            .HasConversion(flightNumberConverter)
            .HasMaxLength(20)
            .IsRequired();

        //var airportConverter = new ValueConverter<Airport, string>(
        //    airport => airport.Code,
        //    code => new Airport(code)
        //);

        //builder.Property(f => f.Origin)
        //    .HasConversion(airportConverter)
        //    .HasMaxLength(10)
        //    .IsRequired();

        //builder.Property(f => f.Destination)
        //    .HasConversion(airportConverter)
        //    .HasMaxLength(10)
        //    .IsRequired();

        builder.OwnsOne(f => f.Origin, origin =>
        {
            origin.Property(o => o.Code).HasColumnName("Origin").HasMaxLength(10);
        });

        builder.OwnsOne(f => f.Destination, dest =>
        {
            dest.Property(d => d.Code).HasColumnName("Destination").HasMaxLength(10);
        });

        builder.Property(f => f.DepartureTime)
            .IsRequired();

        builder.Property(f => f.ArrivalTime)
            .IsRequired();

        // Configure Value Object: Money (Price)
        builder.OwnsOne(f => f.Price, price =>
        {
            price.Property(p => p.Amount)
                .HasColumnName("PriceAmount")
                .IsRequired()
                .HasPrecision(18, 2);

            price.Property(p => p.Currency)
                .HasColumnName("Currency")
                .HasMaxLength(5)
                .IsRequired();
        });

        builder.Property(f => f.SeatClass)
            .HasConversion<int>();

        builder.ToTable("Flights");

    }
}
