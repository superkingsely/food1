using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class parentxchargesources : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_nombaRevenueCenters_NombaAccounts_NombaAccountId",
                table: "nombaRevenueCenters");

            migrationBuilder.DropForeignKey(
                name: "FK_nombaRevenueCenters_RevenueCenters_RevenueCenterId",
                table: "nombaRevenueCenters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_nombaRevenueCenters",
                table: "nombaRevenueCenters");

            migrationBuilder.RenameTable(
                name: "nombaRevenueCenters",
                newName: "NombaRevenueCenters");

            migrationBuilder.RenameIndex(
                name: "IX_nombaRevenueCenters_RevenueCenterId",
                table: "NombaRevenueCenters",
                newName: "IX_NombaRevenueCenters_RevenueCenterId");

            migrationBuilder.RenameIndex(
                name: "IX_nombaRevenueCenters_NombaAccountId",
                table: "NombaRevenueCenters",
                newName: "IX_NombaRevenueCenters_NombaAccountId");

            migrationBuilder.AddColumn<string>(
                name: "SubAccountId",
                table: "NombaRevenueCenters",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_NombaRevenueCenters",
                table: "NombaRevenueCenters",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ChargeSources",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    OrderChargeId = table.Column<string>(type: "text", nullable: true),
                    SourceId = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChargeSources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChargeSources_OrderCharges_OrderChargeId",
                        column: x => x.OrderChargeId,
                        principalTable: "OrderCharges",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ChargeSources_Sources_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemParentSources",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    SourceId = table.Column<string>(type: "text", nullable: false),
                    ItemParentId = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemParentSources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemParentSources_ItemParents_ItemParentId",
                        column: x => x.ItemParentId,
                        principalTable: "ItemParents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemParentSources_Sources_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChargeSources_OrderChargeId",
                table: "ChargeSources",
                column: "OrderChargeId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeSources_SourceId",
                table: "ChargeSources",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParentSources_ItemParentId",
                table: "ItemParentSources",
                column: "ItemParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParentSources_SourceId",
                table: "ItemParentSources",
                column: "SourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_NombaRevenueCenters_NombaAccounts_NombaAccountId",
                table: "NombaRevenueCenters",
                column: "NombaAccountId",
                principalTable: "NombaAccounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NombaRevenueCenters_RevenueCenters_RevenueCenterId",
                table: "NombaRevenueCenters",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NombaRevenueCenters_NombaAccounts_NombaAccountId",
                table: "NombaRevenueCenters");

            migrationBuilder.DropForeignKey(
                name: "FK_NombaRevenueCenters_RevenueCenters_RevenueCenterId",
                table: "NombaRevenueCenters");

            migrationBuilder.DropTable(
                name: "ChargeSources");

            migrationBuilder.DropTable(
                name: "ItemParentSources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NombaRevenueCenters",
                table: "NombaRevenueCenters");

            migrationBuilder.DropColumn(
                name: "SubAccountId",
                table: "NombaRevenueCenters");

            migrationBuilder.RenameTable(
                name: "NombaRevenueCenters",
                newName: "nombaRevenueCenters");

            migrationBuilder.RenameIndex(
                name: "IX_NombaRevenueCenters_RevenueCenterId",
                table: "nombaRevenueCenters",
                newName: "IX_nombaRevenueCenters_RevenueCenterId");

            migrationBuilder.RenameIndex(
                name: "IX_NombaRevenueCenters_NombaAccountId",
                table: "nombaRevenueCenters",
                newName: "IX_nombaRevenueCenters_NombaAccountId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_nombaRevenueCenters",
                table: "nombaRevenueCenters",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_nombaRevenueCenters_NombaAccounts_NombaAccountId",
                table: "nombaRevenueCenters",
                column: "NombaAccountId",
                principalTable: "NombaAccounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_nombaRevenueCenters_RevenueCenters_RevenueCenterId",
                table: "nombaRevenueCenters",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
