

namespace FlightService.Infrastructure.Data.Configurations;

public sealed class FlightReservationConfiguration : IEntityTypeConfiguration<FlightReservation>
{
    public void Configure(EntityTypeBuilder<FlightReservation> b)
    {
        b.ToTable("FlightReservations");
        b.HasKey(x => x.Id);

        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        b.Property(x => x.ExternalBookingId).HasMaxLength(100).IsRequired();
        b.HasIndex(x => new { x.ExternalBookingId, x.FlightId }).IsUnique();

        b.Property(x => x.ConfirmationCode).HasMaxLength(100);
        b.Property(x => x.CreatedAt).IsRequired();
        //b.Property(x => x.UpdatedAtUtc).IsRequired();

        b.Property(x => x.RowVersion).IsRowVersion().IsConcurrencyToken();

        b.HasIndex(x => new { x.ExternalBookingId, x.ProviderCode }).IsUnique();
        b.Property(x => x.ExternalBookingId).HasMaxLength(100).IsRequired();
        b.Property(x => x.ProviderCode).HasMaxLength(50);
        b.Property(x => x.ProviderReservationRef).HasMaxLength(100);
    }
}

