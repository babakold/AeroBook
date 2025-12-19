using BookingService.Domain.Reservations;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.Data.EfCore.Configurations;

public sealed class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> b)
    {
        b.ToTable("Reservations");
        b.HasKey(x => x.Id);

        b.Property(x => x.Status)
         .HasConversion<string>()
         .HasMaxLength(20)
         .IsRequired();

        b.Property(x => x.CreatedAtUtc).IsRequired();
        b.Property(x => x.UpdatedAtUtc).IsRequired();

        b.Property(x => x.RowVersion)
         .IsRowVersion()
         .IsConcurrencyToken();

        // Passengers
        b.OwnsMany(x => x.Passengers, p =>
        {
            p.WithOwner().HasForeignKey("ReservationId");
            p.Property<int>("Id");
            p.HasKey("Id");
            p.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            p.Property(x => x.LastName).HasMaxLength(100).IsRequired();
            p.Property(x => x.Gender).HasMaxLength(10);
            p.Property(x => x.Email).HasMaxLength(200);
            p.Property(x => x.Phone).HasMaxLength(30);
            p.ToTable("ReservationPassengers");
        });

        // Reserved flights
        b.OwnsMany(x => x.Flights, f =>
        {
            f.WithOwner().HasForeignKey("ReservationId");
            f.Property<Guid>("ReservationId");
            f.HasKey(x => x.Id);

            f.Property(x => x.ProviderCode).HasMaxLength(50).IsRequired();
            f.Property(x => x.OfferId).HasMaxLength(100);
            f.Property(x => x.InternalFlightId);

            f.Property(x => x.ReservationReference).HasMaxLength(100);
            f.Property(x => x.ConfirmationCode).HasMaxLength(100);

            f.Property(x => x.HoldUntilUtc);

            f.Property(x => x.Airline).HasMaxLength(100).IsRequired();
            f.Property(x => x.FlightNumber).HasMaxLength(20).IsRequired();
            f.Property(x => x.Origin).HasMaxLength(10).IsRequired();
            f.Property(x => x.Destination).HasMaxLength(10).IsRequired();
            f.Property(x => x.SeatClass).HasMaxLength(20).IsRequired();

            f.Property(x => x.Seats).IsRequired();

            f.Property(x => x.PriceAmount).HasColumnType("decimal(18,2)").IsRequired();
            f.Property(x => x.Currency).HasMaxLength(5).IsRequired();

            f.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

            f.ToTable("ReservedFlights");
        });

        // Payment
        b.Property(x => x.PaymentId);
        b.Property(x => x.PaymentProviderId).HasMaxLength(100);
        b.Property(x => x.PaidAtUtc);
        b.Property(x => x.PaymentFailedAtUtc);
        b.Property(x => x.PaymentFailureReason).HasMaxLength(500);
    }
}