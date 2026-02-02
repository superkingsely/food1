using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class externaltransferreceipt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockTransferReceipt_StockTransfer_StockTransferId",
                table: "StockTransferReceipt");

            migrationBuilder.AlterColumn<string>(
                name: "StockTransferId",
                table: "StockTransferReceipt",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "ReceiptType",
                table: "StockTransferReceipt",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemId",
                table: "ItemStockTransferReceipts",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTransferReceipts_ItemId",
                table: "ItemStockTransferReceipts",
                column: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransferReceipts_Items_ItemId",
                table: "ItemStockTransferReceipts",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransferReceipt_StockTransfer_StockTransferId",
                table: "StockTransferReceipt",
                column: "StockTransferId",
                principalTable: "StockTransfer",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransferReceipts_Items_ItemId",
                table: "ItemStockTransferReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTransferReceipt_StockTransfer_StockTransferId",
                table: "StockTransferReceipt");

            migrationBuilder.DropIndex(
                name: "IX_ItemStockTransferReceipts_ItemId",
                table: "ItemStockTransferReceipts");

            migrationBuilder.DropColumn(
                name: "ReceiptType",
                table: "StockTransferReceipt");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "ItemStockTransferReceipts");

            migrationBuilder.AlterColumn<string>(
                name: "StockTransferId",
                table: "StockTransferReceipt",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransferReceipt_StockTransfer_StockTransferId",
                table: "StockTransferReceipt",
                column: "StockTransferId",
                principalTable: "StockTransfer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
