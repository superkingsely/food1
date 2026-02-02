using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class restaurantlocations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "Locations",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Locations_RestaurantId",
                table: "Locations",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Restaurants_RestaurantId",
                table: "Locations",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Restaurants_RestaurantId",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_RestaurantId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "Locations");
        }
    }
}
