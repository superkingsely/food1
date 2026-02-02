using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class restauranttoUOM : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "UnitOfMeasurements",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasurements_RestaurantId",
                table: "UnitOfMeasurements",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_UnitOfMeasurements_Restaurants_RestaurantId",
                table: "UnitOfMeasurements",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UnitOfMeasurements_Restaurants_RestaurantId",
                table: "UnitOfMeasurements");

            migrationBuilder.DropIndex(
                name: "IX_UnitOfMeasurements_RestaurantId",
                table: "UnitOfMeasurements");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "UnitOfMeasurements");
        }
    }
}
