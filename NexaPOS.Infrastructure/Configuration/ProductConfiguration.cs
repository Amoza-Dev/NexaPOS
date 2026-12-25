using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Configuration;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // =========================
        // Primary Key
        // =========================

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        // =========================
        // Name
        // =========================

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        // =========================
        // SKU
        // =========================

        builder.Property(p => p.SKU)
            .HasMaxLength(100);

        builder.HasIndex(p => p.SKU)
            .IsUnique()
            .HasFilter("[SKU] IS NOT NULL AND [IsDeleted] = 0");

        // =========================
        // Description
        // =========================

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        // =========================
        // Minimum Stock
        // =========================

        builder.Property(p => p.MinimumStock)
            .HasColumnType("decimal(18,3)");

        // =========================
        // Product Image Path
        // =========================

        builder.Property(p => p.MainImagePath)
             .HasMaxLength(500);

        // =========================
        // Category
        // =========================

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}