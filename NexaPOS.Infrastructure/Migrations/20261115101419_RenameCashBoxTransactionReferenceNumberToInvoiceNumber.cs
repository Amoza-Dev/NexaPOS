using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexaPOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameCashBoxTransactionReferenceNumberToInvoiceNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReferenceNumber",
                table: "CashBoxesTransactions",
                newName: "InvoiceNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InvoiceNumber",
                table: "CashBoxesTransactions",
                newName: "ReferenceNumber");
        }
    }
}
