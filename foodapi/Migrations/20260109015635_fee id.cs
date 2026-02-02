using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class feeid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fee_Id",
                table: "Orders");

            migrationBuilder.AddColumn<string>(
                name: "RequestLink",
                table: "StockRequests",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PoThreshold",
                table: "RestaurantSettings",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "FeeId",
                table: "Orders",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestLink",
                table: "StockRequests");

            migrationBuilder.DropColumn(
                name: "PoThreshold",
                table: "RestaurantSettings");

            migrationBuilder.DropColumn(
                name: "FeeId",
                table: "Orders");

            migrationBuilder.AddColumn<string>(
                name: "Fee_Id",
                table: "Orders",
                type: "text",
                nullable: true);
        }
    }
}
