using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class multiplevendorstoitems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackages_Vendors_VendorId",
                table: "ItemPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParents_Vendors_VendorId",
                table: "ItemParents");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_Vendors_VendorId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_VendorId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_ItemParents_VendorId",
                table: "ItemParents");

            migrationBuilder.DropIndex(
                name: "IX_ItemPackages_VendorId",
                table: "ItemPackages");

            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "ItemParents");

            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "ItemPackages");

            migrationBuilder.CreateTable(
                name: "ItemVendors",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    VendorId = table.Column<string>(type: "text", nullable: true),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemVendors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemVendors_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemVendors_Vendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "Vendors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemVendors_ItemId",
                table: "ItemVendors",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemVendors_VendorId",
                table: "ItemVendors",
                column: "VendorId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemVendors");

            migrationBuilder.AddColumn<string>(
                name: "VendorId",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VendorId",
                table: "ItemParents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VendorId",
                table: "ItemPackages",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_VendorId",
                table: "Items",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParents_VendorId",
                table: "ItemParents",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_VendorId",
                table: "ItemPackages",
                column: "VendorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackages_Vendors_VendorId",
                table: "ItemPackages",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParents_Vendors_VendorId",
                table: "ItemParents",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Vendors_VendorId",
                table: "Items",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "Id");
        }
    }
}
