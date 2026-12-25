
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities.CashBoxEntities;

namespace NexaPOS.Infrastructure.Persistence.Configurations.CashBoxes
{
    public class CashBoxTransactionConfiguration
        : IEntityTypeConfiguration<CashBoxTransaction>
    {
        public void Configure(EntityTypeBuilder<CashBoxTransaction> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.TransactionNumber)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);

            builder.Property(x => x.TransactionType)
                .IsRequired();

            builder.Property(x => x.Amount)
                .HasPrecision(18, 4)
                .IsRequired();

            builder.Property(x => x.OriginalAmount)
                .HasPrecision(18, 4);

            builder.Property(x => x.ExchangeRate)
                .HasPrecision(28, 12);

            builder.Property(x => x.TransactionDate)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(500)
                .IsUnicode();

            builder.Property(x => x.Note)
                .HasMaxLength(1000)
                .IsUnicode();

            builder.Property(x => x.InvoiceNumber)
                .HasMaxLength(100)
                .IsUnicode(false);

            // CashBox Relationship
            builder.HasOne(x => x.CashBox)
                .WithMany()
                .HasForeignKey(x => x.CashBoxId)
                .OnDelete(DeleteBehavior.Restrict);

            // Original Currency Relationship
            builder.HasOne(x => x.OriginalCurrency)
                .WithMany()
                .HasForeignKey(x => x.OriginalCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Transaction Number Index
            builder.HasIndex(x => x.TransactionNumber)
                .IsUnique();

            // CashBox Transaction Date Index
            builder.HasIndex(x => new
            {
                x.CashBoxId,
                x.TransactionDate
            });
        }
    }
}
