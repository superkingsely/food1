using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class transferreceipt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransferReceipt_ItemStockTransfers_ItemStockTransf~",
                table: "ItemStockTransferReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransferReceipt_StockTransferReceipt_StockTransfer~",
                table: "ItemStockTransferReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransferReceipt_UnitOfMeasurementRelationships_Uni~",
                table: "ItemStockTransferReceipt");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemStockTransferReceipt",
                table: "ItemStockTransferReceipt");

            migrationBuilder.RenameTable(
                name: "ItemStockTransferReceipt",
                newName: "ItemStockTransferReceipts");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransferReceipt_UnitOfMeasurementRelationshipId",
                table: "ItemStockTransferReceipts",
                newName: "IX_ItemStockTransferReceipts_UnitOfMeasurementRelationshipId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransferReceipt_StockTransferReceiptId",
                table: "ItemStockTransferReceipts",
                newName: "IX_ItemStockTransferReceipts_StockTransferReceiptId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransferReceipt_ItemStockTransferId",
                table: "ItemStockTransferReceipts",
                newName: "IX_ItemStockTransferReceipts_ItemStockTransferId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemStockTransferReceipts",
                table: "ItemStockTransferReceipts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransferReceipts_ItemStockTransfers_ItemStockTrans~",
                table: "ItemStockTransferReceipts",
                column: "ItemStockTransferId",
                principalTable: "ItemStockTransfers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransferReceipts_StockTransferReceipt_StockTransfe~",
                table: "ItemStockTransferReceipts",
                column: "StockTransferReceiptId",
                principalTable: "StockTransferReceipt",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransferReceipts_UnitOfMeasurementRelationships_Un~",
                table: "ItemStockTransferReceipts",
                column: "UnitOfMeasurementRelationshipId",
                principalTable: "UnitOfMeasurementRelationships",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransferReceipts_ItemStockTransfers_ItemStockTrans~",
                table: "ItemStockTransferReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransferReceipts_StockTransferReceipt_StockTransfe~",
                table: "ItemStockTransferReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransferReceipts_UnitOfMeasurementRelationships_Un~",
                table: "ItemStockTransferReceipts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemStockTransferReceipts",
                table: "ItemStockTransferReceipts");

            migrationBuilder.RenameTable(
                name: "ItemStockTransferReceipts",
                newName: "ItemStockTransferReceipt");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransferReceipts_UnitOfMeasurementRelationshipId",
                table: "ItemStockTransferReceipt",
                newName: "IX_ItemStockTransferReceipt_UnitOfMeasurementRelationshipId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransferReceipts_StockTransferReceiptId",
                table: "ItemStockTransferReceipt",
                newName: "IX_ItemStockTransferReceipt_StockTransferReceiptId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransferReceipts_ItemStockTransferId",
                table: "ItemStockTransferReceipt",
                newName: "IX_ItemStockTransferReceipt_ItemStockTransferId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemStockTransferReceipt",
                table: "ItemStockTransferReceipt",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransferReceipt_ItemStockTransfers_ItemStockTransf~",
                table: "ItemStockTransferReceipt",
                column: "ItemStockTransferId",
                principalTable: "ItemStockTransfers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransferReceipt_StockTransferReceipt_StockTransfer~",
                table: "ItemStockTransferReceipt",
                column: "StockTransferReceiptId",
                principalTable: "StockTransferReceipt",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransferReceipt_UnitOfMeasurementRelationships_Uni~",
                table: "ItemStockTransferReceipt",
                column: "UnitOfMeasurementRelationshipId",
                principalTable: "UnitOfMeasurementRelationships",
                principalColumn: "Id");
        }
    }
}
