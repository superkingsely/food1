using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class paystackrevs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PayStackRevCenters",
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
                    table.PrimaryKey("PK_PayStackRevCenters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PayStackRevCenters_NombaAccounts_NombaAccountId",
                        column: x => x.NombaAccountId,
                        principalTable: "NombaAccounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PayStackRevCenters_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PayStackRevCenters_NombaAccountId",
                table: "PayStackRevCenters",
                column: "NombaAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_PayStackRevCenters_RevenueCenterId",
                table: "PayStackRevCenters",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PayStackRevCenters");
        }
    }
}
