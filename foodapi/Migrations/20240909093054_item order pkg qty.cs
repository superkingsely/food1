using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class itemorderpkgqty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PkgQty",
                table: "PackageItemss");

            migrationBuilder.DropColumn(
                name: "PkgQty",
                table: "Orders");

            migrationBuilder.AddColumn<decimal>(
                name: "PkgQty",
                table: "ItemOrders",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PkgQty",
                table: "ItemOrders");

            migrationBuilder.AddColumn<decimal>(
                name: "PkgQty",
                table: "PackageItemss",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PkgQty",
                table: "Orders",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
