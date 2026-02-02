using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class ParentPricerevphoneNo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "RevenueCenters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "InnerPrice",
                table: "ItemParents",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "RevenueCenters");

            migrationBuilder.DropColumn(
                name: "InnerPrice",
                table: "ItemParents");
        }
    }
}
