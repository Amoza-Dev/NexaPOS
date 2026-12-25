
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Configurations;

public class FinancialTransactionConfiguration
    : IEntityTypeConfiguration<FinancialTransaction>
{
    public void Configure(EntityTypeBuilder<FinancialTransaction> builder)
    {
        builder.ToTable("FinancialTransactions");

        builder.HasKey(x => x.Id);

        // =========================================================
        // AMOUNTS
        // =========================================================

        builder.Property(x => x.OriginalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        // =========================================================
        // EXCHANGE RATE
        // =========================================================

        builder.Property(x => x.ExchangeRate)
            .HasPrecision(18, 6)
            .IsRequired();

        // =========================================================
        // BASIC
        // =========================================================

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.Date)
            .IsRequired();

        // =========================================================
        // ACCOUNT
        // =========================================================

        builder.HasOne(x => x.Account)
            .WithMany(x => x.FinancialTransactions)
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================================================
        // ORIGINAL CURRENCY
        // =========================================================

        builder.HasOne(x => x.OriginalCurrency)
            .WithMany()
            .HasForeignKey(x => x.OriginalCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================================================
        // INDEXES
        // =========================================================

        builder.HasIndex(x => x.AccountId);

        builder.HasIndex(x => x.OriginalCurrencyId);

        builder.HasIndex(x => x.Date);

        builder.HasIndex(x => x.ReferenceNumber);
    }
}
