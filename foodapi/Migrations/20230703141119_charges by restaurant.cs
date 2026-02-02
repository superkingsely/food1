using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class chargesbyrestaurant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "OrderCharges",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "ChargeTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "ChargeOrders",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderCharges_RestaurantId",
                table: "OrderCharges",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTypes_RestaurantId",
                table: "ChargeTypes",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeOrders_RestaurantId",
                table: "ChargeOrders",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeOrders_Restaurants_RestaurantId",
                table: "ChargeOrders",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeTypes_Restaurants_RestaurantId",
                table: "ChargeTypes",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderCharges_Restaurants_RestaurantId",
                table: "OrderCharges",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargeOrders_Restaurants_RestaurantId",
                table: "ChargeOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeTypes_Restaurants_RestaurantId",
                table: "ChargeTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderCharges_Restaurants_RestaurantId",
                table: "OrderCharges");

            migrationBuilder.DropIndex(
                name: "IX_OrderCharges_RestaurantId",
                table: "OrderCharges");

            migrationBuilder.DropIndex(
                name: "IX_ChargeTypes_RestaurantId",
                table: "ChargeTypes");

            migrationBuilder.DropIndex(
                name: "IX_ChargeOrders_RestaurantId",
                table: "ChargeOrders");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "OrderCharges");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "ChargeTypes");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "ChargeOrders");
        }
    }
}
