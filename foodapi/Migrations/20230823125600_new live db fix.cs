using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class newlivedbfix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackages_RevenueCenters_RevenueCenterId",
                table: "ItemPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParents_RevenueCenters_RevenueCenterId",
                table: "ItemParents");

            migrationBuilder.DropIndex(
                name: "IX_ItemParents_RevenueCenterId",
                table: "ItemParents");

            migrationBuilder.DropIndex(
                name: "IX_ItemPackages_RevenueCenterId",
                table: "ItemPackages");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "ItemParents");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "ItemPackages");

            migrationBuilder.CreateTable(
                name: "PackageRevenueCenter",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    ItemPackageId = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageRevenueCenter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackageRevenueCenter_ItemPackages_ItemPackageId",
                        column: x => x.ItemPackageId,
                        principalTable: "ItemPackages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PackageRevenueCenter_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParentRevenueCenter",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    ItemParentId = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentRevenueCenter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParentRevenueCenter_ItemParents_ItemParentId",
                        column: x => x.ItemParentId,
                        principalTable: "ItemParents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ParentRevenueCenter_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PackageRevenueCenter_ItemPackageId",
                table: "PackageRevenueCenter",
                column: "ItemPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageRevenueCenter_RevenueCenterId",
                table: "PackageRevenueCenter",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentRevenueCenter_ItemParentId",
                table: "ParentRevenueCenter",
                column: "ItemParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentRevenueCenter_RevenueCenterId",
                table: "ParentRevenueCenter",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PackageRevenueCenter");

            migrationBuilder.DropTable(
                name: "ParentRevenueCenter");

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "ItemParents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "ItemPackages",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemParents_RevenueCenterId",
                table: "ItemParents",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_RevenueCenterId",
                table: "ItemPackages",
                column: "RevenueCenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackages_RevenueCenters_RevenueCenterId",
                table: "ItemPackages",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParents_RevenueCenters_RevenueCenterId",
                table: "ItemParents",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");
        }
    }
}
