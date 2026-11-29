using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Configuration;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        // =========================================================
        // Primary Key
        // =========================================================

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .ValueGeneratedNever();


        // =========================================================
        // Name
        // =========================================================

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(200);

        // =========================================================
        // Branch Code
        // =========================================================

        builder.Property(b => b.BranchCode)
            .IsRequired();

        builder.Property(b => b.BranchCode)
            .IsUnicode();

        // =========================================================
        // Address
        // =========================================================

        builder.Property(b => b.Address)
            .HasMaxLength(500);


        // =========================================================
        // Phone
        // =========================================================

        builder.Property(b => b.Phone)
            .HasMaxLength(50);


        // =========================================================
        // Branch → Storehouses
        // =========================================================

        builder.HasMany(b => b.Storehouses)
            .WithOne(s => s.Branch)
            .HasForeignKey(s => s.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}