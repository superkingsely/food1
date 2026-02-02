using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class recipeitemedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxQty",
                table: "RecipeParents");

            migrationBuilder.AddColumn<int>(
                name: "MaxQty",
                table: "Items",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxQty",
                table: "Items");

            migrationBuilder.AddColumn<int>(
                name: "MaxQty",
                table: "RecipeParents",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
