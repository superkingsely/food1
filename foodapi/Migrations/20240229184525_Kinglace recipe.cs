using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class Kinglacerecipe : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MaxQty",
                table: "Items",
                newName: "Limit");

            migrationBuilder.AddColumn<int>(
                name: "MaxQty",
                table: "RecipeParents",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BaseUnit",
                table: "Items",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxQty",
                table: "RecipeParents");

            migrationBuilder.DropColumn(
                name: "BaseUnit",
                table: "Items");

            migrationBuilder.RenameColumn(
                name: "Limit",
                table: "Items",
                newName: "MaxQty");
        }
    }
}
