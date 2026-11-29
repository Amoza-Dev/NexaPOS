using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Configuration;

public class ProductUnitConfiguration
    : IEntityTypeConfiguration<ProductUnit>
{
    public void Configure(EntityTypeBuilder<ProductUnit> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .ValueGeneratedNever();

        builder.Property(u => u.ConversionFactor)
            .HasColumnType("decimal(18,4)");

        builder.Property(u => u.CostPrice)
            .HasColumnType("decimal(18,2)");

        builder.Property(u => u.SellingPrice)
            .HasColumnType("decimal(18,2)");

        // =========================
        // هەمان یەکە تەنها یەکجار بۆ هەر بەرهەمێکی چالاک
        // =========================

        builder.HasIndex(u => new { u.ProductId, u.UnitId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(u => u.Product)
            .WithMany(p => p.ProductUnits)
            .HasForeignKey(u => u.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(u => u.Unit)
            .WithMany()
            .HasForeignKey(u => u.UnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}