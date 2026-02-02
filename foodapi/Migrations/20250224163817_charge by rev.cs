using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class chargebyrev : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveryDay",
                table: "OrderCharges",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "OrderCharges",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderCharges_RevenueCenterId",
                table: "OrderCharges",
                column: "RevenueCenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderCharges_RevenueCenters_RevenueCenterId",
                table: "OrderCharges",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderCharges_RevenueCenters_RevenueCenterId",
                table: "OrderCharges");

            migrationBuilder.DropIndex(
                name: "IX_OrderCharges_RevenueCenterId",
                table: "OrderCharges");

            migrationBuilder.DropColumn(
                name: "DeliveryDay",
                table: "OrderCharges");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "OrderCharges");
        }
    }
}
