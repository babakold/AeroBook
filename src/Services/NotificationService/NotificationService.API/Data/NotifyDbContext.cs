using Microsoft.EntityFrameworkCore;
using NotificationService.API.Models;

namespace NotificationService.API.Data;

public sealed class NotifyDbContext(DbContextOptions<NotifyDbContext> options) : DbContext(options)
{
    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<ProcessedMessage>(b =>
        {
            b.ToTable("ProcessedMessages");
            b.HasKey(x => x.Id);
            b.Property(x => x.MessageType).HasMaxLength(200).IsRequired();
            b.Property(x => x.ProcessedAtUtc).IsRequired();
        });
    }
}