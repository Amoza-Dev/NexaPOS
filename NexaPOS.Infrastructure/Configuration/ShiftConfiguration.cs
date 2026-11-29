
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Configuration;

public class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        // =========================================================
        // Primary Key
        // =========================================================

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedNever();


        // =========================================================
        // Name
        // =========================================================

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);


        // =========================================================
        // Manager Name
        // =========================================================

        builder.Property(s => s.ManagerName)
            .HasMaxLength(200);


        // =========================================================
        // Start Time
        // =========================================================

        builder.Property(s => s.StartTime)
            .IsRequired();


        // =========================================================
        // End Time
        // =========================================================

        builder.Property(s => s.EndTime)
            .IsRequired();


        // =========================================================
        // Shift → Branch
        // =========================================================

        builder.HasOne(s => s.Branch)
            .WithMany()
            .HasForeignKey(s => s.BranchId)
            .OnDelete(DeleteBehavior.Restrict);


        // =========================================================
        // Unique Name Per Branch
        // =========================================================

        builder.HasIndex(s => new { s.Name, s.BranchId })
            .IsUnique();
    }
}
