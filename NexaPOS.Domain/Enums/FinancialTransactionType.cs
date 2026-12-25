namespace NexaPOS.Domain.Enums;

public enum FinancialTransactionType
{
    OpeningBalance = 0,
    Purchase = 1,
    PurchaseDiscount = 2,
    Sale = 3,
    SaleDiscount = 4,
    Payment = 5,
    PaymentDiscount = 6,
    Receipt = 7,
    ReceiptDiscount = 8,
    Return = 9,
    DamageAdjustment = 10,
    Adjustment = 11,
    Other = 12,
    OpeningBalanceCredit = 13,
    AdjustmentOutgoing = 14
}