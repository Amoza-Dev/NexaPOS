namespace NexaPOS.Application.DTOs.Account;

public class CreateAccountDto
{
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
    // CURRENCY
    // =========================================================
    public Guid CurrencyId { get; set; }

    // =========================================================
    // STATUS
    // =========================================================

    public bool IsActive { get; set; } = true;

    // =========================================================
    // BRANCH
    // =========================================================

    // Admin دەتوانێت لق دیاری بکات.
    // بەڵام AccountService دواتر
    // لەگەڵ CurrentBranchContext پشکنینی دەکات.

    public Guid? BranchId { get; set; }
}

