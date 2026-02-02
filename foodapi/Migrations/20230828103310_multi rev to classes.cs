using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class multirevtoclasses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemClasses_RevenueCenters_RevenueCenterId",
                table: "ItemClasses");

            migrationBuilder.DropIndex(
                name: "IX_ItemClasses_RevenueCenterId",
                table: "ItemClasses");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "ItemClasses");

            migrationBuilder.CreateTable(
                name: "ClassRevCenters",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    ItemClassId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassRevCenters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassRevCenters_ItemClasses_ItemClassId",
                        column: x => x.ItemClassId,
                        principalTable: "ItemClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClassRevCenters_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClassRevCenters_ItemClassId",
                table: "ClassRevCenters",
                column: "ItemClassId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassRevCenters_RevenueCenterId",
                table: "ClassRevCenters",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClassRevCenters");

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "ItemClasses",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemClasses_RevenueCenterId",
                table: "ItemClasses",
                column: "RevenueCenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemClasses_RevenueCenters_RevenueCenterId",
                table: "ItemClasses",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");
        }
    }
}
