using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexaPOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDefaultCashBoxToApplicationUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DefaultCashBoxId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_DefaultCashBoxId",
                table: "Users",
                column: "DefaultCashBoxId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_CashBoxes_DefaultCashBoxId",
                table: "Users",
                column: "DefaultCashBoxId",
                principalTable: "CashBoxes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_CashBoxes_DefaultCashBoxId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_DefaultCashBoxId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DefaultCashBoxId",
                table: "Users");
        }
    }
}
