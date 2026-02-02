using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class edittaxmodel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageAltText",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ImageAltText",
                table: "ItemParents");

            migrationBuilder.DropColumn(
                name: "ImageAltText",
                table: "ItemPackages");

            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "Taxes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Unit",
                table: "Items",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Admins",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Taxes_RestaurantId",
                table: "Taxes",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Taxes_Restaurants_RestaurantId",
                table: "Taxes",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Taxes_Restaurants_RestaurantId",
                table: "Taxes");

            migrationBuilder.DropIndex(
                name: "IX_Taxes_RestaurantId",
                table: "Taxes");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "Taxes");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Admins");

            migrationBuilder.AddColumn<string>(
                name: "ImageAltText",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageAltText",
                table: "ItemParents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageAltText",
                table: "ItemPackages",
                type: "text",
                nullable: true);
        }
    }
}
