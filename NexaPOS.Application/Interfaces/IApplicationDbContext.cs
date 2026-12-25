using Microsoft.EntityFrameworkCore;
using NexaPOS.Domain.Entities;
using NexaPOS.Domain.Entities.CashBoxEntities;

namespace NexaPOS.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }

    DbSet<ProductUnit> ProductUnits { get; }

    DbSet<ProductBarcode> ProductBarcodes { get; }

    DbSet<Category> Categories { get; }

    DbSet<Unit> Units { get; }

    DbSet<Currency> Currencies { get; }

    DbSet<ExchangeRate> ExchangeRates { get; }

    DbSet<ExchangeRateHistory> ExchangeRateHistories { get; }

    DbSet<Branch> Branches { get; }

    DbSet<Storehouse> Storehouses { get; }

    DbSet<Shift> Shifts { get; }

    DbSet<Account> Accounts { get; }
    DbSet<FinancialTransaction> FinancialTransactions { get; }
    DbSet<NumberingSequence> NumberingSequences { get; }

    DbSet<CashBox> CashBoxes { get; }

    DbSet<CashBoxTransaction> CashBoxesTransactions { get; }

    DbSet<CashBoxOutIn> CashBoxesOutIn { get; }

    DbSet<CashBoxTransfer> CashBoxTransfers { get; }

    DbSet<ExpenseType> ExpenseTypes { get; }
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

