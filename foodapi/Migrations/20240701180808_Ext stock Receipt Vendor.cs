using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class ExtstockReceiptVendor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VendorId",
                table: "PurchaseReceipts",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipts_VendorId",
                table: "PurchaseReceipts",
                column: "VendorId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipts_Vendors_VendorId",
                table: "PurchaseReceipts",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipts_Vendors_VendorId",
                table: "PurchaseReceipts");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseReceipts_VendorId",
                table: "PurchaseReceipts");

            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "PurchaseReceipts");
        }
    }
}
