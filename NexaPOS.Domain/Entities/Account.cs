
using NexaPOS.Domain.Common;

namespace NexaPOS.Domain.Entities;

public class Account : AuditableEntity
{
    // =========================================================
    // BASIC INFORMATION
    // =========================================================

    public required string AccountNumber { get; set; }

    public required string Name { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? Notes { get; set; }

    // =========================================================
    // ACCOUNT TYPE
    // =========================================================

    public bool IsCustomer { get; set; }

    public bool IsSupplier { get; set; }

    public bool IsExpense { get; set; }

    public bool IsOther { get; set; }

    // =========================================================
    // CURRENCY
    // =========================================================

    public Guid CurrencyId { get; set; }

    public virtual Currency Currency { get; set; } = null!;

    // =========================================================
    // OPENING BALANCE
    // =========================================================

    public decimal OpeningBalance { get; set; }

    // =========================================================
    // STATUS
    // =========================================================

    public bool IsActive { get; set; } = true;

    // =========================================================
    // BRANCH
    // =========================================================

    public Guid BranchId { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    // =========================================================
    // FINANCIAL TRANSACTIONS
    // =========================================================

    public virtual ICollection<FinancialTransaction> FinancialTransactions
    { get; set; }
        = new List<FinancialTransaction>();
}
