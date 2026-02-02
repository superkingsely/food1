using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class storelocationedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransfer_Items_ItemId",
                table: "ItemStockTransfer");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransfer_StockTransfer_StockTransferId",
                table: "ItemStockTransfer");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransfer_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStockTransfer");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransferReceipt_ItemStockTransfer_ItemStockTransfe~",
                table: "ItemStockTransferReceipt");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemStockTransfer",
                table: "ItemStockTransfer");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "QuantityUOM",
                table: "ItemStockTransfer");

            migrationBuilder.RenameTable(
                name: "ItemStockTransfer",
                newName: "ItemStockTransfers");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransfer_UnitOfMeasurementId",
                table: "ItemStockTransfers",
                newName: "IX_ItemStockTransfers_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransfer_StockTransferId",
                table: "ItemStockTransfers",
                newName: "IX_ItemStockTransfers_StockTransferId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransfer_ItemId",
                table: "ItemStockTransfers",
                newName: "IX_ItemStockTransfers_ItemId");

            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasurementRelationshipId",
                table: "ItemStockTransferReceipt",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasurementRelationshipId",
                table: "ItemStockTransfers",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemStockTransfers",
                table: "ItemStockTransfers",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTransferReceipt_UnitOfMeasurementRelationshipId",
                table: "ItemStockTransferReceipt",
                column: "UnitOfMeasurementRelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTransfers_UnitOfMeasurementRelationshipId",
                table: "ItemStockTransfers",
                column: "UnitOfMeasurementRelationshipId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransferReceipt_ItemStockTransfers_ItemStockTransf~",
                table: "ItemStockTransferReceipt",
                column: "ItemStockTransferId",
                principalTable: "ItemStockTransfers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransferReceipt_UnitOfMeasurementRelationships_Uni~",
                table: "ItemStockTransferReceipt",
                column: "UnitOfMeasurementRelationshipId",
                principalTable: "UnitOfMeasurementRelationships",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransfers_Items_ItemId",
                table: "ItemStockTransfers",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransfers_StockTransfer_StockTransferId",
                table: "ItemStockTransfers",
                column: "StockTransferId",
                principalTable: "StockTransfer",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransfers_UnitOfMeasurementRelationships_UnitOfMea~",
                table: "ItemStockTransfers",
                column: "UnitOfMeasurementRelationshipId",
                principalTable: "UnitOfMeasurementRelationships",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransfers_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStockTransfers",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransferReceipt_ItemStockTransfers_ItemStockTransf~",
                table: "ItemStockTransferReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransferReceipt_UnitOfMeasurementRelationships_Uni~",
                table: "ItemStockTransferReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransfers_Items_ItemId",
                table: "ItemStockTransfers");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransfers_StockTransfer_StockTransferId",
                table: "ItemStockTransfers");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransfers_UnitOfMeasurementRelationships_UnitOfMea~",
                table: "ItemStockTransfers");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTransfers_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStockTransfers");

            migrationBuilder.DropIndex(
                name: "IX_ItemStockTransferReceipt_UnitOfMeasurementRelationshipId",
                table: "ItemStockTransferReceipt");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemStockTransfers",
                table: "ItemStockTransfers");

            migrationBuilder.DropIndex(
                name: "IX_ItemStockTransfers_UnitOfMeasurementRelationshipId",
                table: "ItemStockTransfers");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasurementRelationshipId",
                table: "ItemStockTransferReceipt");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasurementRelationshipId",
                table: "ItemStockTransfers");

            migrationBuilder.RenameTable(
                name: "ItemStockTransfers",
                newName: "ItemStockTransfer");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransfers_UnitOfMeasurementId",
                table: "ItemStockTransfer",
                newName: "IX_ItemStockTransfer_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransfers_StockTransferId",
                table: "ItemStockTransfer",
                newName: "IX_ItemStockTransfer_StockTransferId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTransfers_ItemId",
                table: "ItemStockTransfer",
                newName: "IX_ItemStockTransfer_ItemId");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Locations",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Locations",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "QuantityUOM",
                table: "ItemStockTransfer",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemStockTransfer",
                table: "ItemStockTransfer",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransfer_Items_ItemId",
                table: "ItemStockTransfer",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransfer_StockTransfer_StockTransferId",
                table: "ItemStockTransfer",
                column: "StockTransferId",
                principalTable: "StockTransfer",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransfer_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStockTransfer",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTransferReceipt_ItemStockTransfer_ItemStockTransfe~",
                table: "ItemStockTransferReceipt",
                column: "ItemStockTransferId",
                principalTable: "ItemStockTransfer",
                principalColumn: "Id");
        }
    }
}
