using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class WemaImplementation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WemaRevCenters",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    NombaAccountId = table.Column<string>(type: "text", nullable: true),
                    BusinessId = table.Column<string>(type: "text", nullable: true),
                    MerchantId = table.Column<string>(type: "text", nullable: true),
                    SubBusinessCode = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WemaRevCenters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WemaRevCenters_NombaAccounts_NombaAccountId",
                        column: x => x.NombaAccountId,
                        principalTable: "NombaAccounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WemaRevCenters_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WemaSplitCodes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    WemaRevCenterId = table.Column<string>(type: "text", nullable: false),
                    SplitCodeHigh = table.Column<string>(type: "text", nullable: true),
                    SplitCodeLow = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WemaSplitCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WemaSplitCodes_WemaRevCenters_WemaRevCenterId",
                        column: x => x.WemaRevCenterId,
                        principalTable: "WemaRevCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WemaRevCenters_NombaAccountId",
                table: "WemaRevCenters",
                column: "NombaAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_WemaRevCenters_RevenueCenterId",
                table: "WemaRevCenters",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_WemaSplitCodes_WemaRevCenterId",
                table: "WemaSplitCodes",
                column: "WemaRevCenterId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WemaSplitCodes");

            migrationBuilder.DropTable(
                name: "WemaRevCenters");
        }
    }
}
