
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Persistence.Configurations;

public class ExchangeRateConfiguration
    : IEntityTypeConfiguration<ExchangeRate>
{
    public void Configure(
        EntityTypeBuilder<ExchangeRate> builder)
    {
        // Primary Key
        builder.HasKey(x => x.Id);

        // Rate
        builder.Property(x => x.Rate)
               .HasPrecision(28, 12)
               .IsRequired();

        // Currency
        builder.HasOne(x => x.Currency)
               .WithMany()
               .HasForeignKey(x => x.CurrencyId)
               .OnDelete(DeleteBehavior.Restrict);

        // One Rate Per Currency
        builder.HasIndex(x => x.CurrencyId)
               .IsUnique()
               .HasFilter("[IsDeleted] = 0");
    }
}
