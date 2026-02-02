using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class receipts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RejectedById",
                table: "StockRequests",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectedById",
                table: "PurchaseReceipts",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockRequests_RejectedById",
                table: "StockRequests",
                column: "RejectedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipts_RejectedById",
                table: "PurchaseReceipts",
                column: "RejectedById");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipts_AspNetUsers_RejectedById",
                table: "PurchaseReceipts",
                column: "RejectedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockRequests_AspNetUsers_RejectedById",
                table: "StockRequests",
                column: "RejectedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipts_AspNetUsers_RejectedById",
                table: "PurchaseReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_StockRequests_AspNetUsers_RejectedById",
                table: "StockRequests");

            migrationBuilder.DropIndex(
                name: "IX_StockRequests_RejectedById",
                table: "StockRequests");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseReceipts_RejectedById",
                table: "PurchaseReceipts");

            migrationBuilder.DropColumn(
                name: "RejectedById",
                table: "StockRequests");

            migrationBuilder.DropColumn(
                name: "RejectedById",
                table: "PurchaseReceipts");
        }
    }
}
