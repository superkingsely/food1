using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class BannerImagesFeatureItems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "RevenueCenters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PickupAvailable",
                table: "RevenueCenters",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "State",
                table: "RevenueCenters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasWebsite",
                table: "Restaurants",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ToppingClassId",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BannerImages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BannerImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BannerImages_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FeatureItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    ItemClassId = table.Column<string>(type: "text", nullable: true),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeatureItems_ItemClasses_ItemClassId",
                        column: x => x.ItemClassId,
                        principalTable: "ItemClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeatureItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeatureItems_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Items_ToppingClassId",
                table: "Items",
                column: "ToppingClassId");

            migrationBuilder.CreateIndex(
                name: "IX_BannerImages_RestaurantId",
                table: "BannerImages",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_FeatureItems_ItemClassId",
                table: "FeatureItems",
                column: "ItemClassId");

            migrationBuilder.CreateIndex(
                name: "IX_FeatureItems_ItemId",
                table: "FeatureItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_FeatureItems_RestaurantId",
                table: "FeatureItems",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_ItemClasses_ToppingClassId",
                table: "Items",
                column: "ToppingClassId",
                principalTable: "ItemClasses",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_ItemClasses_ToppingClassId",
                table: "Items");

            migrationBuilder.DropTable(
                name: "BannerImages");

            migrationBuilder.DropTable(
                name: "FeatureItems");

            migrationBuilder.DropIndex(
                name: "IX_Items_ToppingClassId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "RevenueCenters");

            migrationBuilder.DropColumn(
                name: "PickupAvailable",
                table: "RevenueCenters");

            migrationBuilder.DropColumn(
                name: "State",
                table: "RevenueCenters");

            migrationBuilder.DropColumn(
                name: "HasWebsite",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ToppingClassId",
                table: "Items");
        }
    }
}
