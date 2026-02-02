using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class payoutrestaurantsettings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PayoutAccountNumber",
                table: "RevenueCenters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayoutBankCode",
                table: "RevenueCenters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayoutBankName",
                table: "RevenueCenters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceAccountName",
                table: "RevenueCenters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceAccountNumber",
                table: "RevenueCenters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PayoutEnabled",
                table: "Restaurants",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PayoutType",
                table: "Restaurants",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PayoutAccountNumber",
                table: "RevenueCenters");

            migrationBuilder.DropColumn(
                name: "PayoutBankCode",
                table: "RevenueCenters");

            migrationBuilder.DropColumn(
                name: "PayoutBankName",
                table: "RevenueCenters");

            migrationBuilder.DropColumn(
                name: "SourceAccountName",
                table: "RevenueCenters");

            migrationBuilder.DropColumn(
                name: "SourceAccountNumber",
                table: "RevenueCenters");

            migrationBuilder.DropColumn(
                name: "PayoutEnabled",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "PayoutType",
                table: "Restaurants");
        }
    }
}
