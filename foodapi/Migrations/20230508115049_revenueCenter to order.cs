using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class revenueCentertoorder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasRefunds",
                table: "Orders",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsVoid",
                table: "Orders",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_RevenueCenterId",
                table: "Orders",
                column: "RevenueCenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_RevenueCenters_RevenueCenterId",
                table: "Orders",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_RevenueCenters_RevenueCenterId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_RevenueCenterId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "HasRefunds",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "IsVoid",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "Orders");
        }
    }
}
