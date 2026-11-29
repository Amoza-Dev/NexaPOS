using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Configuration;

public class ProductBarcodeConfiguration
    : IEntityTypeConfiguration<ProductBarcode>
{
    public void Configure(EntityTypeBuilder<ProductBarcode> builder)
    {
        // =========================
        // Primary Key
        // =========================

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .ValueGeneratedNever();

        // =========================
        // Name
        // =========================

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(200);

        // =========================
        // Barcode
        // =========================

        builder.Property(b => b.Barcode)
            .IsRequired()
            .HasMaxLength(100);

        // =========================
        // Unique Active Barcode
        // =========================

        builder.HasIndex(b => b.Barcode)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        // =========================
        // Product
        // =========================

        builder.HasOne(b => b.Product)
            .WithMany(p => p.ProductBarcodes)
            .HasForeignKey(b => b.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}