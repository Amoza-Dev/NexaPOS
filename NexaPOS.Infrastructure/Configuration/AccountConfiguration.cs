using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Persistence.Configurations;

public class AccountConfiguration
    : IEntityTypeConfiguration<Account>
{
    public void Configure(
        EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();


        // =========================================================
        // ACCOUNT NUMBER
        // =========================================================

        builder.Property(x => x.AccountNumber)
            .IsRequired()
            .HasMaxLength(20);


        // =========================================================
        // BASIC
        // =========================================================

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Phone)
            .HasMaxLength(50);

        builder.Property(x => x.Address)
            .HasMaxLength(500);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);


        // =========================================================
        // MONEY
        // =========================================================

        builder.Property(x => x.OpeningBalance)
            .HasPrecision(18, 2);

        // =========================================================
        // CURRENCY
        // =========================================================

        builder.Property(x => x.CurrencyId)
            .IsRequired();

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.CurrencyId);

        // =========================================================
        // BRANCH
        // =========================================================

        builder.Property(x => x.BranchId)
            .IsRequired();

        builder.HasOne(x => x.Branch)
            .WithMany()
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);


        // =========================================================
        // INDEXES
        // =========================================================

        builder.HasIndex(x => x.BranchId);

        builder.HasIndex(x => new
        {
            x.BranchId,
            x.AccountNumber
        })
        .IsUnique();

        builder.HasIndex(x => new
        {
            x.BranchId,
            x.Name
        });
    }
}