
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Common;
using NexaPOS.Domain.Entities;
using NexaPOS.Domain.Entities.CashBoxEntities;
using NexaPOS.Identity;
using System.Reflection;

namespace NexaPOS.Infrastructure.Persistence;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>,
      IApplicationDbContext
{
    // =========================================================
    // Constructor
    // =========================================================

    private readonly ICurrentUserService _currentUserService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService currentUserService)
        : base(options)
    {
        _currentUserService = currentUserService;
    }

    // =========================================================
    // DbSets
    // =========================================================

    public DbSet<Product> Products
        => Set<Product>();

    public DbSet<ProductUnit> ProductUnits
        => Set<ProductUnit>();

    public DbSet<ProductBarcode> ProductBarcodes
        => Set<ProductBarcode>();

    public DbSet<Category> Categories
        => Set<Category>();

    public DbSet<Unit> Units
        => Set<Unit>();

    public DbSet<Currency> Currencies
        => Set<Currency>();

    public DbSet<ExchangeRate> ExchangeRates
        => Set<ExchangeRate>();

    public DbSet<ExchangeRateHistory> ExchangeRateHistories
        => Set<ExchangeRateHistory>();

    public DbSet<Branch> Branches
        => Set<Branch>();

    public DbSet<Storehouse> Storehouses
        => Set<Storehouse>();

    public DbSet<Account> Accounts
        => Set<Account>();

    public DbSet<FinancialTransaction> FinancialTransactions
        => Set<FinancialTransaction>();

    public DbSet<NumberingSequence> NumberingSequences
        => Set<NumberingSequence>();

    public DbSet<Shift> Shifts
        => Set<Shift>();

    public DbSet<CashBox> CashBoxes
        => Set<CashBox>();

    public DbSet<CashBoxTransaction> CashBoxesTransactions
        => Set<CashBoxTransaction>();

    public DbSet<CashBoxOutIn> CashBoxesOutIn
        => Set<CashBoxOutIn>();

    public DbSet<ExpenseType> ExpenseTypes
        => Set<ExpenseType>();

    public DbSet<CashBoxTransfer> CashBoxTransfers { get; set; }

    // =========================================================
    // Model Configuration
    // =========================================================

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =====================================================
        // Identity Tables
        // =====================================================

        modelBuilder.Entity<ApplicationUser>()
            .ToTable("Users");

        modelBuilder.Entity<ApplicationRole>()
            .ToTable("Roles");

        modelBuilder.Entity<IdentityUserRole<Guid>>()
            .ToTable("UserRoles");

        modelBuilder.Entity<IdentityUserClaim<Guid>>()
            .ToTable("UserClaims");

        modelBuilder.Entity<IdentityUserLogin<Guid>>()
            .ToTable("UserLogins");

        modelBuilder.Entity<IdentityRoleClaim<Guid>>()
            .ToTable("RoleClaims");

        modelBuilder.Entity<IdentityUserToken<Guid>>()
            .ToTable("UserTokens");

        // =====================================================
        // Entity Configurations
        // =====================================================

        modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly());


        // =====================================================
        // ApplicationUser - Default CashBox Relationship
        // =====================================================

        modelBuilder.Entity<ApplicationUser>()
            .HasOne(user => user.DefaultCashBox)
            .WithMany()
            .HasForeignKey(user => user.DefaultCashBoxId)
            .OnDelete(DeleteBehavior.Restrict);

    }

    // =========================================================
    // Save Changes
    // =========================================================

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();

        return await base.SaveChangesAsync(cancellationToken);
    }

    // =========================================================
    // Audit Information
    // =========================================================

    private void ApplyAuditInformation()
    {
        var currentUserId = _currentUserService.UserId;
        var now = DateTime.UtcNow;

        var entries = ChangeTracker
            .Entries<AuditableEntity>()
            .Where(entry =>
                entry.State == EntityState.Added ||
                entry.State == EntityState.Modified ||
                entry.State == EntityState.Deleted)
            .ToList();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                // =================================================
                // Added
                // =================================================

                case EntityState.Added:

                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = currentUserId;

                    entry.Entity.IsDeleted = false;
                    entry.Entity.DeletedAt = null;
                    entry.Entity.DeletedBy = null;

                    break;

                // =================================================
                // Modified
                // =================================================

                case EntityState.Modified:

                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = currentUserId;

                    // پاراستنی زانیارییەکانی دروستکردنی سەرەتایی
                    entry.Property(x => x.CreatedAt).IsModified = false;
                    entry.Property(x => x.CreatedBy).IsModified = false;

                    // پشکنینی ئەوەی IsDeleted گۆڕدراوە یان نا
                    var isDeletedModified =
                        entry.Property(x => x.IsDeleted).IsModified;

                    if (isDeletedModified)
                    {
                        if (entry.Entity.IsDeleted)
                        {
                            // Soft Delete
                            entry.Entity.DeletedAt = now;
                            entry.Entity.DeletedBy = currentUserId;
                        }
                        else
                        {
                            // Restore
                            entry.Entity.DeletedAt = null;
                            entry.Entity.DeletedBy = null;
                        }

                        entry.Property(x => x.DeletedAt).IsModified = true;
                        entry.Property(x => x.DeletedBy).IsModified = true;
                    }
                    else
                    {
                        // ڕێگری لە دەستکاریکردنی ڕاستەوخۆی زانیارییەکانی سڕینەوە
                        entry.Property(x => x.DeletedAt).IsModified = false;
                        entry.Property(x => x.DeletedBy).IsModified = false;
                    }

                    break;

                // =================================================
                // Deleted
                // =================================================

                case EntityState.Deleted:

                    // گۆڕینی سڕینەوەی ڕاستەوخۆ بۆ Soft Delete
                    entry.State = EntityState.Modified;

                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = now;
                    entry.Entity.DeletedBy = currentUserId;

                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = currentUserId;

                    // پاراستنی زانیارییەکانی دروستکردنی سەرەتایی
                    entry.Property(x => x.CreatedAt).IsModified = false;
                    entry.Property(x => x.CreatedBy).IsModified = false;

                    break;
            }
        }
    }
}
