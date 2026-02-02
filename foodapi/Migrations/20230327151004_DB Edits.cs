using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    /// <inheritdoc />
    public partial class DBEdits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrder_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrder_Items_ItemId",
                table: "ItemOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrder_Orders_OrderId",
                table: "ItemOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrder_Restaurants_RestaurantId",
                table: "ItemOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrder_RevenueCenters_RevenueCenterId",
                table: "ItemOrder");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemOrder",
                table: "ItemOrder");

            migrationBuilder.RenameTable(
                name: "ItemOrder",
                newName: "ItemOrders");

            migrationBuilder.RenameIndex(
                name: "IX_ItemOrder_RevenueCenterId",
                table: "ItemOrders",
                newName: "IX_ItemOrders_RevenueCenterId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemOrder_RestaurantId",
                table: "ItemOrders",
                newName: "IX_ItemOrders_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemOrder_OrderId",
                table: "ItemOrders",
                newName: "IX_ItemOrders_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemOrder_ItemPreparationAreaId",
                table: "ItemOrders",
                newName: "IX_ItemOrders_ItemPreparationAreaId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemOrder_ItemId",
                table: "ItemOrders",
                newName: "IX_ItemOrders_ItemId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemOrders",
                table: "ItemOrders",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemOrders",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_Items_ItemId",
                table: "ItemOrders",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_Orders_OrderId",
                table: "ItemOrders",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_Restaurants_RestaurantId",
                table: "ItemOrders",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_RevenueCenters_RevenueCenterId",
                table: "ItemOrders",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_Items_ItemId",
                table: "ItemOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_Orders_OrderId",
                table: "ItemOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_Restaurants_RestaurantId",
                table: "ItemOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_RevenueCenters_RevenueCenterId",
                table: "ItemOrders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemOrders",
                table: "ItemOrders");

            migrationBuilder.RenameTable(
                name: "ItemOrders",
                newName: "ItemOrder");

            migrationBuilder.RenameIndex(
                name: "IX_ItemOrders_RevenueCenterId",
                table: "ItemOrder",
                newName: "IX_ItemOrder_RevenueCenterId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemOrders_RestaurantId",
                table: "ItemOrder",
                newName: "IX_ItemOrder_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemOrders_OrderId",
                table: "ItemOrder",
                newName: "IX_ItemOrder_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemOrders_ItemPreparationAreaId",
                table: "ItemOrder",
                newName: "IX_ItemOrder_ItemPreparationAreaId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemOrders_ItemId",
                table: "ItemOrder",
                newName: "IX_ItemOrder_ItemId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemOrder",
                table: "ItemOrder",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrder_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemOrder",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrder_Items_ItemId",
                table: "ItemOrder",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrder_Orders_OrderId",
                table: "ItemOrder",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrder_Restaurants_RestaurantId",
                table: "ItemOrder",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrder_RevenueCenters_RevenueCenterId",
                table: "ItemOrder",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");
        }
    }
}
