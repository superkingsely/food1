using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class stocktakeadjustment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTake_ItemStoreLocations_ItemStoreId",
                table: "ItemStockTake");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTake_StockTake_StockTakeId",
                table: "ItemStockTake");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTake_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStockTake");

            migrationBuilder.DropForeignKey(
                name: "FK_StockLogs_StockTake_StockTakeId",
                table: "StockLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTake_AspNetUsers_UserId",
                table: "StockTake");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTake_Locations_StoreLocationId",
                table: "StockTake");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTake_Restaurants_RestaurantId",
                table: "StockTake");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StockTake",
                table: "StockTake");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemStockTake",
                table: "ItemStockTake");

            migrationBuilder.RenameTable(
                name: "StockTake",
                newName: "StockTakes");

            migrationBuilder.RenameTable(
                name: "ItemStockTake",
                newName: "ItemStockTakes");

            migrationBuilder.RenameIndex(
                name: "IX_StockTake_UserId",
                table: "StockTakes",
                newName: "IX_StockTakes_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_StockTake_StoreLocationId",
                table: "StockTakes",
                newName: "IX_StockTakes_StoreLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_StockTake_RestaurantId",
                table: "StockTakes",
                newName: "IX_StockTakes_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTake_UnitOfMeasurementId",
                table: "ItemStockTakes",
                newName: "IX_ItemStockTakes_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTake_StockTakeId",
                table: "ItemStockTakes",
                newName: "IX_ItemStockTakes_StockTakeId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTake_ItemStoreId",
                table: "ItemStockTakes",
                newName: "IX_ItemStockTakes_ItemStoreId");

            migrationBuilder.AddColumn<decimal>(
                name: "Tip",
                table: "Orders",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "ItemStockTakes",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StockTakes",
                table: "StockTakes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemStockTakes",
                table: "ItemStockTakes",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "StockAdjustments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: false),
                    StockTakeId = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockAdjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockAdjustments_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockAdjustments_StockTakes_StockTakeId",
                        column: x => x.StockTakeId,
                        principalTable: "StockTakes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_RestaurantId",
                table: "StockAdjustments",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_StockTakeId",
                table: "StockAdjustments",
                column: "StockTakeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTakes_ItemStoreLocations_ItemStoreId",
                table: "ItemStockTakes",
                column: "ItemStoreId",
                principalTable: "ItemStoreLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTakes_StockTakes_StockTakeId",
                table: "ItemStockTakes",
                column: "StockTakeId",
                principalTable: "StockTakes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTakes_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStockTakes",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StockLogs_StockTakes_StockTakeId",
                table: "StockLogs",
                column: "StockTakeId",
                principalTable: "StockTakes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTakes_AspNetUsers_UserId",
                table: "StockTakes",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTakes_Locations_StoreLocationId",
                table: "StockTakes",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StockTakes_Restaurants_RestaurantId",
                table: "StockTakes",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTakes_ItemStoreLocations_ItemStoreId",
                table: "ItemStockTakes");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTakes_StockTakes_StockTakeId",
                table: "ItemStockTakes");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTakes_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStockTakes");

            migrationBuilder.DropForeignKey(
                name: "FK_StockLogs_StockTakes_StockTakeId",
                table: "StockLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTakes_AspNetUsers_UserId",
                table: "StockTakes");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTakes_Locations_StoreLocationId",
                table: "StockTakes");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTakes_Restaurants_RestaurantId",
                table: "StockTakes");

            migrationBuilder.DropTable(
                name: "StockAdjustments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StockTakes",
                table: "StockTakes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemStockTakes",
                table: "ItemStockTakes");

            migrationBuilder.DropColumn(
                name: "Tip",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "ItemStockTakes");

            migrationBuilder.RenameTable(
                name: "StockTakes",
                newName: "StockTake");

            migrationBuilder.RenameTable(
                name: "ItemStockTakes",
                newName: "ItemStockTake");

            migrationBuilder.RenameIndex(
                name: "IX_StockTakes_UserId",
                table: "StockTake",
                newName: "IX_StockTake_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_StockTakes_StoreLocationId",
                table: "StockTake",
                newName: "IX_StockTake_StoreLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_StockTakes_RestaurantId",
                table: "StockTake",
                newName: "IX_StockTake_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTakes_UnitOfMeasurementId",
                table: "ItemStockTake",
                newName: "IX_ItemStockTake_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTakes_StockTakeId",
                table: "ItemStockTake",
                newName: "IX_ItemStockTake_StockTakeId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStockTakes_ItemStoreId",
                table: "ItemStockTake",
                newName: "IX_ItemStockTake_ItemStoreId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StockTake",
                table: "StockTake",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemStockTake",
                table: "ItemStockTake",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTake_ItemStoreLocations_ItemStoreId",
                table: "ItemStockTake",
                column: "ItemStoreId",
                principalTable: "ItemStoreLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTake_StockTake_StockTakeId",
                table: "ItemStockTake",
                column: "StockTakeId",
                principalTable: "StockTake",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTake_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStockTake",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StockLogs_StockTake_StockTakeId",
                table: "StockLogs",
                column: "StockTakeId",
                principalTable: "StockTake",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTake_AspNetUsers_UserId",
                table: "StockTake",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTake_Locations_StoreLocationId",
                table: "StockTake",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StockTake_Restaurants_RestaurantId",
                table: "StockTake",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
