using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class EditPackageParents : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "PackageParentItems",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Unit",
                table: "PackageParentItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "PackageItems",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Unit",
                table: "PackageItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "PackageParentItems");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "PackageParentItems");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "PackageItems");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "PackageItems");
        }
    }
}
