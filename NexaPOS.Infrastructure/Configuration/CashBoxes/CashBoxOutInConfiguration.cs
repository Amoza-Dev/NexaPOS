using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Persistence.Configurations.CashBoxes
{
    public class CashBoxOutInConfiguration : IEntityTypeConfiguration<CashBoxOutIn>
    {
        public void Configure(EntityTypeBuilder<CashBoxOutIn> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TransactionNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Amount)
                .HasPrecision(18, 4)
                .IsRequired();

            builder.Property(x => x.Type)
                .IsRequired();

            builder.Property(x => x.TransactionDate)
                .IsRequired();

            builder.Property(x => x.Note)
                .HasMaxLength(500);

            builder.HasOne(x => x.CashBox)
                .WithMany()
                .HasForeignKey(x => x.CashBoxId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.TransactionNumber)
                .IsUnique();
        }
    }
}