using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class multichargerevcenter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderCharges_RevenueCenters_RevenueCenterId",
                table: "OrderCharges");

            migrationBuilder.DropIndex(
                name: "IX_OrderCharges_RevenueCenterId",
                table: "OrderCharges");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "OrderCharges");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiryDate",
                table: "OrderCharges",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "MinAmount",
                table: "OrderCharges",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "ChargeRevCenters",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    OrderChargeId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChargeRevCenters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChargeRevCenters_OrderCharges_OrderChargeId",
                        column: x => x.OrderChargeId,
                        principalTable: "OrderCharges",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ChargeRevCenters_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChargeRevCenters_OrderChargeId",
                table: "ChargeRevCenters",
                column: "OrderChargeId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeRevCenters_RevenueCenterId",
                table: "ChargeRevCenters",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChargeRevCenters");

            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "OrderCharges");

            migrationBuilder.DropColumn(
                name: "MinAmount",
                table: "OrderCharges");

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
    }
}
