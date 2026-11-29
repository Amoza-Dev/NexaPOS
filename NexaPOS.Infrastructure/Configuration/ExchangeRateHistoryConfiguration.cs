using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Persistence.Configurations;

public class ExchangeRateHistoryConfiguration
    : IEntityTypeConfiguration<ExchangeRateHistory>
{
    public void Configure(
        EntityTypeBuilder<ExchangeRateHistory> builder)
    {
        // Primary Key
        builder.HasKey(x => x.Id);

        // Old Rate
        builder.Property(x => x.OldRate)
               .HasPrecision(28, 12)
               .IsRequired();

        // New Rate
        builder.Property(x => x.NewRate)
               .HasPrecision(28, 12)
               .IsRequired();

        // Note
        builder.Property(x => x.Note)
               .HasMaxLength(500);

        // Exchange Rate Relationship
        builder.HasOne(x => x.ExchangeRate)
               .WithMany()
               .HasForeignKey(x => x.ExchangeRateId)
               .OnDelete(DeleteBehavior.Restrict);

        // Unique / Index
        builder.HasIndex(x => x.ExchangeRateId);
    }
}