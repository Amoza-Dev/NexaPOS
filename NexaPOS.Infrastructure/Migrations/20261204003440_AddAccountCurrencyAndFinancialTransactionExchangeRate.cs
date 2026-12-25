using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexaPOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountCurrencyAndFinancialTransactionExchangeRate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FinancialTransactions_Currencies_CurrencyId",
                table: "FinancialTransactions");

            migrationBuilder.RenameColumn(
                name: "CurrencyId",
                table: "FinancialTransactions",
                newName: "OriginalCurrencyId");

            migrationBuilder.RenameIndex(
                name: "IX_FinancialTransactions_CurrencyId",
                table: "FinancialTransactions",
                newName: "IX_FinancialTransactions_OriginalCurrencyId");

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalAmount",
                table: "FinancialTransactions",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "CurrencyId",
                table: "Accounts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_CurrencyId",
                table: "Accounts",
                column: "CurrencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Currencies_CurrencyId",
                table: "Accounts",
                column: "CurrencyId",
                principalTable: "Currencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FinancialTransactions_Currencies_OriginalCurrencyId",
                table: "FinancialTransactions",
                column: "OriginalCurrencyId",
                principalTable: "Currencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Currencies_CurrencyId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_FinancialTransactions_Currencies_OriginalCurrencyId",
                table: "FinancialTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Accounts_CurrencyId",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "OriginalAmount",
                table: "FinancialTransactions");

            migrationBuilder.DropColumn(
                name: "CurrencyId",
                table: "Accounts");

            migrationBuilder.RenameColumn(
                name: "OriginalCurrencyId",
                table: "FinancialTransactions",
                newName: "CurrencyId");

            migrationBuilder.RenameIndex(
                name: "IX_FinancialTransactions_OriginalCurrencyId",
                table: "FinancialTransactions",
                newName: "IX_FinancialTransactions_CurrencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_FinancialTransactions_Currencies_CurrencyId",
                table: "FinancialTransactions",
                column: "CurrencyId",
                principalTable: "Currencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
