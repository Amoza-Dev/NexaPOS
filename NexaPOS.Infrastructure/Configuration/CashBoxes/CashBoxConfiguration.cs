
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities.CashBoxEntities;

namespace NexaPOS.Infrastructure.Persistence.Configurations.CashBoxes
{
    public class CashBoxConfiguration : IEntityTypeConfiguration<CashBox>
    {
        public void Configure(EntityTypeBuilder<CashBox> builder)
        {
            // Primary Key
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            // Name
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200)
                .IsUnicode();

            // Description
            builder.Property(x => x.Description)
                .HasMaxLength(500)
                .IsUnicode();

            // IsActive
            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // Branch Relationship
            builder.HasOne(x => x.Branch)
                .WithMany()
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // Currency Relationship
            builder.HasOne(x => x.Currency)
                .WithMany()
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique Index: BranchId + Name
            builder.HasIndex(x => new { x.BranchId, x.Name })
                .IsUnique();
        }
    }
}
