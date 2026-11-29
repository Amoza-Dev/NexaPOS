using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexaPOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddExchangeRateHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExchangeRateHistories_ExchangeRates_ExchangeRateId",
                table: "ExchangeRateHistories");

            migrationBuilder.AlterColumn<decimal>(
                name: "OldRate",
                table: "ExchangeRateHistories",
                type: "decimal(28,12)",
                precision: 28,
                scale: 12,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "ExchangeRateHistories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "NewRate",
                table: "ExchangeRateHistories",
                type: "decimal(28,12)",
                precision: 28,
                scale: 12,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddForeignKey(
                name: "FK_ExchangeRateHistories_ExchangeRates_ExchangeRateId",
                table: "ExchangeRateHistories",
                column: "ExchangeRateId",
                principalTable: "ExchangeRates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExchangeRateHistories_ExchangeRates_ExchangeRateId",
                table: "ExchangeRateHistories");

            migrationBuilder.AlterColumn<decimal>(
                name: "OldRate",
                table: "ExchangeRateHistories",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(28,12)",
                oldPrecision: 28,
                oldScale: 12);

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "ExchangeRateHistories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "NewRate",
                table: "ExchangeRateHistories",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(28,12)",
                oldPrecision: 28,
                oldScale: 12);

            migrationBuilder.AddForeignKey(
                name: "FK_ExchangeRateHistories_ExchangeRates_ExchangeRateId",
                table: "ExchangeRateHistories",
                column: "ExchangeRateId",
                principalTable: "ExchangeRates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
