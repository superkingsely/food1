using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class RejectReasons : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RejectReason",
                table: "StockTransferReceipt",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectReason",
                table: "StockTransfer",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectReason",
                table: "StockRequests",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectReason",
                table: "PurchaseReceipts",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RejectReason",
                table: "StockTransferReceipt");

            migrationBuilder.DropColumn(
                name: "RejectReason",
                table: "StockTransfer");

            migrationBuilder.DropColumn(
                name: "RejectReason",
                table: "StockRequests");

            migrationBuilder.DropColumn(
                name: "RejectReason",
                table: "PurchaseReceipts");
        }
    }
}
