using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class restaurnantidtopckgprnt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "ItemParents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "ItemPackages",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemParents_RestaurantId",
                table: "ItemParents",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_RestaurantId",
                table: "ItemPackages",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackages_Restaurants_RestaurantId",
                table: "ItemPackages",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParents_Restaurants_RestaurantId",
                table: "ItemParents",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackages_Restaurants_RestaurantId",
                table: "ItemPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParents_Restaurants_RestaurantId",
                table: "ItemParents");

            migrationBuilder.DropIndex(
                name: "IX_ItemParents_RestaurantId",
                table: "ItemParents");

            migrationBuilder.DropIndex(
                name: "IX_ItemPackages_RestaurantId",
                table: "ItemPackages");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "ItemParents");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "ItemPackages");
        }
    }
}
