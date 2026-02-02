using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class itemimplementation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Locations_StoreLocationId",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_RevenueCenters_RevenueCenterId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_RevenueCenterId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_StoreLocationId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "StoreLocationId",
                table: "Items");

            migrationBuilder.AlterColumn<double>(
                name: "QuantityNeeded",
                table: "ItemStockTransfers",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<double>(
                name: "ReorderLevel",
                table: "Items",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AlterColumn<double>(
                name: "QuantityDesired",
                table: "ItemRequests",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateTable(
                name: "ItemLocation",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    StoreLocationId = table.Column<string>(type: "text", nullable: true),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemLocation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemLocation_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemLocation_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemRevenueCenter",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemRevenueCenter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemRevenueCenter_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemRevenueCenter_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PriceBooks",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceBooks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceBooks_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PriceBookItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    PriceBookId = table.Column<string>(type: "text", nullable: true),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    ItemPackageId = table.Column<string>(type: "text", nullable: true),
                    ItemParentId = table.Column<string>(type: "text", nullable: true),
                    ItemRecipeId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceBookItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceBookItems_ItemPackages_ItemPackageId",
                        column: x => x.ItemPackageId,
                        principalTable: "ItemPackages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PriceBookItems_ItemParents_ItemParentId",
                        column: x => x.ItemParentId,
                        principalTable: "ItemParents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PriceBookItems_ItemRecipes_ItemRecipeId",
                        column: x => x.ItemRecipeId,
                        principalTable: "ItemRecipes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PriceBookItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PriceBookItems_PriceBooks_PriceBookId",
                        column: x => x.PriceBookId,
                        principalTable: "PriceBooks",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemPrices",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    PriceBookItemId = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemPrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemPrices_PriceBookItems_PriceBookItemId",
                        column: x => x.PriceBookItemId,
                        principalTable: "PriceBookItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemPrices_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemLocation_ItemId",
                table: "ItemLocation",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemLocation_StoreLocationId",
                table: "ItemLocation",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPrices_PriceBookItemId",
                table: "ItemPrices",
                column: "PriceBookItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPrices_RevenueCenterId",
                table: "ItemPrices",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRevenueCenter_ItemId",
                table: "ItemRevenueCenter",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRevenueCenter_RevenueCenterId",
                table: "ItemRevenueCenter",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceBookItems_ItemId",
                table: "PriceBookItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceBookItems_ItemPackageId",
                table: "PriceBookItems",
                column: "ItemPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceBookItems_ItemParentId",
                table: "PriceBookItems",
                column: "ItemParentId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceBookItems_ItemRecipeId",
                table: "PriceBookItems",
                column: "ItemRecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceBookItems_PriceBookId",
                table: "PriceBookItems",
                column: "PriceBookId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceBooks_RestaurantId",
                table: "PriceBooks",
                column: "RestaurantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemLocation");

            migrationBuilder.DropTable(
                name: "ItemPrices");

            migrationBuilder.DropTable(
                name: "ItemRevenueCenter");

            migrationBuilder.DropTable(
                name: "PriceBookItems");

            migrationBuilder.DropTable(
                name: "PriceBooks");

            migrationBuilder.DropColumn(
                name: "ReorderLevel",
                table: "Items");

            migrationBuilder.AlterColumn<int>(
                name: "QuantityNeeded",
                table: "ItemStockTransfers",
                type: "integer",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StoreLocationId",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "QuantityDesired",
                table: "ItemRequests",
                type: "integer",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.CreateIndex(
                name: "IX_Items_RevenueCenterId",
                table: "Items",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_StoreLocationId",
                table: "Items",
                column: "StoreLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Locations_StoreLocationId",
                table: "Items",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_RevenueCenters_RevenueCenterId",
                table: "Items",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");
        }
    }
}
