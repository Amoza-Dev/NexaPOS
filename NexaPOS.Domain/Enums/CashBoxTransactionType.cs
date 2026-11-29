namespace NexaPOS.Domain.Enums;

public enum CashBoxTransactionType
{
    OpeningBalance = 1,
    CashIn = 2,
    CashOut = 3,
    Sales = 4,
    PurchasePayment = 5,
    Expense = 6,
    TransferIn = 7,
    TransferOut = 8,
    CustomerPayment = 9,
    CustomerRefund = 10
}