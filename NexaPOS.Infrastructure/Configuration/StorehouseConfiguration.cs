using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Configuration;

public class StorehouseConfiguration : IEntityTypeConfiguration<Storehouse>
{
    public void Configure(EntityTypeBuilder<Storehouse> builder)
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
        // Description
        // =========================================================

        builder.Property(s => s.Description)
            .HasMaxLength(1000);


        // =========================================================
        // Manager Name
        // =========================================================

        builder.Property(s => s.ManagerName)
            .HasMaxLength(200);


        // =========================================================
        // Branch
        // =========================================================

        builder.HasOne(s => s.Branch)
            .WithMany(b => b.Storehouses)
            .HasForeignKey(s => s.BranchId)
            .OnDelete(DeleteBehavior.Restrict);


        // =========================================================
        // IsDefault
        // Only one default Storehouse per Branch
        // =========================================================

        builder.HasIndex(s => new
        {
            s.BranchId,
            s.IsDefault
        })
        .IsUnique()
        .HasFilter("[IsDefault] = 1 AND [IsDeleted] = 0");
    }
}