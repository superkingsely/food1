using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class stockreceipttypesfix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeliveryLocationId",
                table: "PurchaseReceipts",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "Quantity",
                table: "ItemPurchaseReceipts",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ItemPurchaseReceipts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemId",
                table: "ItemPurchaseReceipts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasurementId",
                table: "ItemPurchaseReceipts",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipts_DeliveryLocationId",
                table: "PurchaseReceipts",
                column: "DeliveryLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPurchaseReceipts_ItemId",
                table: "ItemPurchaseReceipts",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPurchaseReceipts_UnitOfMeasurementId",
                table: "ItemPurchaseReceipts",
                column: "UnitOfMeasurementId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseReceipts_Items_ItemId",
                table: "ItemPurchaseReceipts",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseReceipts_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemPurchaseReceipts",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipts_Locations_DeliveryLocationId",
                table: "PurchaseReceipts",
                column: "DeliveryLocationId",
                principalTable: "Locations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseReceipts_Items_ItemId",
                table: "ItemPurchaseReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseReceipts_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemPurchaseReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipts_Locations_DeliveryLocationId",
                table: "PurchaseReceipts");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseReceipts_DeliveryLocationId",
                table: "PurchaseReceipts");

            migrationBuilder.DropIndex(
                name: "IX_ItemPurchaseReceipts_ItemId",
                table: "ItemPurchaseReceipts");

            migrationBuilder.DropIndex(
                name: "IX_ItemPurchaseReceipts_UnitOfMeasurementId",
                table: "ItemPurchaseReceipts");

            migrationBuilder.DropColumn(
                name: "DeliveryLocationId",
                table: "PurchaseReceipts");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "ItemPurchaseReceipts");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "ItemPurchaseReceipts");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasurementId",
                table: "ItemPurchaseReceipts");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "ItemPurchaseReceipts",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision");
        }
    }
}
