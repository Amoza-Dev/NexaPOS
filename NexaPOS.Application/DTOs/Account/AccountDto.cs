namespace NexaPOS.Application.DTOs.Account;

public class AccountDto
{
    public Guid Id { get; set; }

    // =========================================================
    // ACCOUNT NUMBER
    // =========================================================

    public string AccountNumber { get; set; } = string.Empty;

    // =========================================================
    // BASIC INFORMATION
    // =========================================================

    public string Name { get; set; } = string.Empty;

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
    // OPENING BALANCE
    // =========================================================

    public decimal OpeningBalance { get; set; }

    // =========================================================
    // STATUS
    // =========================================================

    public bool IsActive { get; set; }

    // =========================================================
    // CURRENCY
    // =========================================================

    public Guid CurrencyId { get; set; }

    public string? CurrencyCode { get; set; }

    public string? CurrencyName { get; set; }

    public string? CurrencySymbol { get; set; }

    // =========================================================
    // BRANCH
    // =========================================================

    public Guid BranchId { get; set; }

    public string? BranchName { get; set; }

    // =========================================================
    // AUDIT
    // =========================================================

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}

