using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities.CashBoxEntities;

namespace NexaPOS.Infrastructure.Configuration.CashBoxes
{
    public class CashBoxTransferConfiguration
        : IEntityTypeConfiguration<CashBoxTransfer>
    {
        public void Configure(EntityTypeBuilder<CashBoxTransfer> builder)
        {
            builder.ToTable("CashBoxTransfers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TransferNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.TransferNumber)
                .IsUnique();

            builder.Property(x => x.FromAmount)
                .HasPrecision(18, 4);

            builder.Property(x => x.ToAmount)
                .HasPrecision(18, 4);

            builder.Property(x => x.ExchangeRate)
                .HasPrecision(28, 12);

            builder.Property(x => x.TransferDate)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.Note)
                .HasMaxLength(1000);

            builder.HasOne(x => x.FromCashBox)
                .WithMany()
                .HasForeignKey(x => x.FromCashBoxId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ToCashBox)
                .WithMany()
                .HasForeignKey(x => x.ToCashBoxId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Currency)
                .WithMany()
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}