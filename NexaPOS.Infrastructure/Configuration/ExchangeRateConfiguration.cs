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
        // =========================
        // Primary Key
        // =========================

        builder.HasKey(x => x.Id);


        // =========================
        // Rate
        // =========================

        builder.Property(x => x.Rate)
               .HasPrecision(28, 12)
               .IsRequired();


        // =========================
        // From Currency
        // =========================

        builder.HasOne(x => x.FromCurrency)
               .WithMany()
               .HasForeignKey(x => x.FromCurrencyId)
               .OnDelete(DeleteBehavior.Restrict);


        // =========================
        // To Currency
        // =========================

        builder.HasOne(x => x.ToCurrency)
               .WithMany()
               .HasForeignKey(x => x.ToCurrencyId)
               .OnDelete(DeleteBehavior.Restrict);


        // =========================
        // Unique Currency Pair
        // =========================

        builder.HasIndex(x => new
        {
            x.FromCurrencyId,
            x.ToCurrencyId
        })
        .IsUnique()
        .HasFilter("[IsDeleted] = 0");
    }
}