using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class edititemorder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_Restaurants_RestaurantId",
                table: "ItemOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_RevenueCenters_RevenueCenterId",
                table: "ItemOrders");

            migrationBuilder.DropIndex(
                name: "IX_ItemOrders_RestaurantId",
                table: "ItemOrders");

            migrationBuilder.DropIndex(
                name: "IX_ItemOrders_RevenueCenterId",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "ItemOrders");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "ItemOrders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "ItemOrders",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemOrders_RestaurantId",
                table: "ItemOrders",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOrders_RevenueCenterId",
                table: "ItemOrders",
                column: "RevenueCenterId");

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
    }
}
