using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class Rejectedby : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RejectedById",
                table: "StockTransferReceipt",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferReceipt_RejectedById",
                table: "StockTransferReceipt",
                column: "RejectedById");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransferReceipt_AspNetUsers_RejectedById",
                table: "StockTransferReceipt",
                column: "RejectedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockTransferReceipt_AspNetUsers_RejectedById",
                table: "StockTransferReceipt");

            migrationBuilder.DropIndex(
                name: "IX_StockTransferReceipt_RejectedById",
                table: "StockTransferReceipt");

            migrationBuilder.DropColumn(
                name: "RejectedById",
                table: "StockTransferReceipt");
        }
    }
}
