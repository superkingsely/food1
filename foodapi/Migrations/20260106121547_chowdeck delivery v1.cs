using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class chowdeckdeliveryv1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ChowDeckVirtualAccount",
                table: "Restaurants",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "ThirdPartyDelivery",
                table: "Restaurants",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Fee_Id",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThirdPartyDelivery",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ThirdPartyDeliveryFee",
                table: "Orders",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChowDeckVirtualAccount",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "ThirdPartyDelivery",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "Fee_Id",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ThirdPartyDelivery",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ThirdPartyDeliveryFee",
                table: "Orders");
        }
    }
}
