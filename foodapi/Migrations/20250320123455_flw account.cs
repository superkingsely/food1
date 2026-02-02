using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class flwaccount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FlwRevenueCenters",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    NombaAccountId = table.Column<string>(type: "text", nullable: true),
                    SubAccountId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlwRevenueCenters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FlwRevenueCenters_NombaAccounts_NombaAccountId",
                        column: x => x.NombaAccountId,
                        principalTable: "NombaAccounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FlwRevenueCenters_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FlwRevenueCenters_NombaAccountId",
                table: "FlwRevenueCenters",
                column: "NombaAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_FlwRevenueCenters_RevenueCenterId",
                table: "FlwRevenueCenters",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FlwRevenueCenters");
        }
    }
}
