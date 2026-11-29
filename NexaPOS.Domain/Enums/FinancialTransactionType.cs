namespace NexaPOS.Domain.Enums;

public enum FinancialTransactionType
{
    OpeningBalance,

    Purchase,
    PurchaseDiscount,

    Sale,
    SaleDiscount,

    Payment,
    PaymentDiscount,

    Receipt,
    ReceiptDiscount,

    Return,

    DamageAdjustment,

    Adjustment,

    Other
}