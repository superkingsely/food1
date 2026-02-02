using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class loyaltyrateperrevcenter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoyaltyValue",
                table: "LoyaltyConfigs");

            migrationBuilder.AddColumn<decimal>(
                name: "LoyaltyValue",
                table: "LoyaltyRevs",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidFrom",
                table: "Loyalties",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidTo",
                table: "Loyalties",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoyaltyValue",
                table: "LoyaltyRevs");

            migrationBuilder.DropColumn(
                name: "ValidFrom",
                table: "Loyalties");

            migrationBuilder.DropColumn(
                name: "ValidTo",
                table: "Loyalties");

            migrationBuilder.AddColumn<decimal>(
                name: "LoyaltyValue",
                table: "LoyaltyConfigs",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
