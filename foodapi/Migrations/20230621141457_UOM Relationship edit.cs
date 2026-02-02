using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class UOMRelationshipedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTake_ItemStoreLocation_ItemStoreId",
                table: "ItemStockTake");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStoreLocation_Items_ItemId",
                table: "ItemStoreLocation");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStoreLocation_Locations_StoreLocationId",
                table: "ItemStoreLocation");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStoreLocation_Restaurants_RestaurantId",
                table: "ItemStoreLocation");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStoreLocation_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStoreLocation");

            migrationBuilder.DropForeignKey(
                name: "FK_UnitOfMeasurementRelationships_UnitOfMeasurements_UnitOneId",
                table: "UnitOfMeasurementRelationships");

            migrationBuilder.DropForeignKey(
                name: "FK_UnitOfMeasurementRelationships_UnitOfMeasurements_UnitTwoId",
                table: "UnitOfMeasurementRelationships");

            migrationBuilder.DropIndex(
                name: "IX_UnitOfMeasurementRelationships_UnitOneId",
                table: "UnitOfMeasurementRelationships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemStoreLocation",
                table: "ItemStoreLocation");

            migrationBuilder.DropColumn(
                name: "Relationship",
                table: "UnitOfMeasurementRelationships");

            migrationBuilder.DropColumn(
                name: "UnitOneId",
                table: "UnitOfMeasurementRelationships");

            migrationBuilder.RenameTable(
                name: "ItemStoreLocation",
                newName: "ItemStoreLocations");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "UnitOfMeasurementRelationships",
                newName: "Ratio");

            migrationBuilder.RenameColumn(
                name: "UnitTwoId",
                table: "UnitOfMeasurementRelationships",
                newName: "UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_UnitOfMeasurementRelationships_UnitTwoId",
                table: "UnitOfMeasurementRelationships",
                newName: "IX_UnitOfMeasurementRelationships_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStoreLocation_UnitOfMeasurementId",
                table: "ItemStoreLocations",
                newName: "IX_ItemStoreLocations_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStoreLocation_StoreLocationId",
                table: "ItemStoreLocations",
                newName: "IX_ItemStoreLocations_StoreLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStoreLocation_RestaurantId",
                table: "ItemStoreLocations",
                newName: "IX_ItemStoreLocations_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStoreLocation_ItemId",
                table: "ItemStoreLocations",
                newName: "IX_ItemStoreLocations_ItemId");

            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasurementRelationshipId",
                table: "ItemPurchaseRequests",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemStoreLocations",
                table: "ItemStoreLocations",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ItemStoreReorder",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemStoreId = table.Column<string>(type: "text", nullable: false),
                    StoreLocationId = table.Column<string>(type: "text", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: false),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: false),
                    ReorderQuantity = table.Column<double>(type: "double precision", nullable: false),
                    ReorderLevel = table.Column<double>(type: "double precision", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemStoreReorder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemStoreReorder_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemStoreReorder_ItemStoreLocations_ItemStoreId",
                        column: x => x.ItemStoreId,
                        principalTable: "ItemStoreLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemStoreReorder_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemStoreReorder_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemPurchaseRequests_UnitOfMeasurementRelationshipId",
                table: "ItemPurchaseRequests",
                column: "UnitOfMeasurementRelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStoreReorder_ItemId",
                table: "ItemStoreReorder",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStoreReorder_ItemStoreId",
                table: "ItemStoreReorder",
                column: "ItemStoreId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemStoreReorder_StoreLocationId",
                table: "ItemStoreReorder",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStoreReorder_UnitOfMeasurementId",
                table: "ItemStoreReorder",
                column: "UnitOfMeasurementId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseRequests_UnitOfMeasurementRelationships_UnitOfM~",
                table: "ItemPurchaseRequests",
                column: "UnitOfMeasurementRelationshipId",
                principalTable: "UnitOfMeasurementRelationships",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTake_ItemStoreLocations_ItemStoreId",
                table: "ItemStockTake",
                column: "ItemStoreId",
                principalTable: "ItemStoreLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStoreLocations_Items_ItemId",
                table: "ItemStoreLocations",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStoreLocations_Locations_StoreLocationId",
                table: "ItemStoreLocations",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStoreLocations_Restaurants_RestaurantId",
                table: "ItemStoreLocations",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStoreLocations_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStoreLocations",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UnitOfMeasurementRelationships_UnitOfMeasurements_UnitOfMea~",
                table: "UnitOfMeasurementRelationships",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseRequests_UnitOfMeasurementRelationships_UnitOfM~",
                table: "ItemPurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockTake_ItemStoreLocations_ItemStoreId",
                table: "ItemStockTake");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStoreLocations_Items_ItemId",
                table: "ItemStoreLocations");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStoreLocations_Locations_StoreLocationId",
                table: "ItemStoreLocations");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStoreLocations_Restaurants_RestaurantId",
                table: "ItemStoreLocations");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStoreLocations_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStoreLocations");

            migrationBuilder.DropForeignKey(
                name: "FK_UnitOfMeasurementRelationships_UnitOfMeasurements_UnitOfMea~",
                table: "UnitOfMeasurementRelationships");

            migrationBuilder.DropTable(
                name: "ItemStoreReorder");

            migrationBuilder.DropIndex(
                name: "IX_ItemPurchaseRequests_UnitOfMeasurementRelationshipId",
                table: "ItemPurchaseRequests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemStoreLocations",
                table: "ItemStoreLocations");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasurementRelationshipId",
                table: "ItemPurchaseRequests");

            migrationBuilder.RenameTable(
                name: "ItemStoreLocations",
                newName: "ItemStoreLocation");

            migrationBuilder.RenameColumn(
                name: "UnitOfMeasurementId",
                table: "UnitOfMeasurementRelationships",
                newName: "UnitTwoId");

            migrationBuilder.RenameColumn(
                name: "Ratio",
                table: "UnitOfMeasurementRelationships",
                newName: "Value");

            migrationBuilder.RenameIndex(
                name: "IX_UnitOfMeasurementRelationships_UnitOfMeasurementId",
                table: "UnitOfMeasurementRelationships",
                newName: "IX_UnitOfMeasurementRelationships_UnitTwoId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStoreLocations_UnitOfMeasurementId",
                table: "ItemStoreLocation",
                newName: "IX_ItemStoreLocation_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStoreLocations_StoreLocationId",
                table: "ItemStoreLocation",
                newName: "IX_ItemStoreLocation_StoreLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStoreLocations_RestaurantId",
                table: "ItemStoreLocation",
                newName: "IX_ItemStoreLocation_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemStoreLocations_ItemId",
                table: "ItemStoreLocation",
                newName: "IX_ItemStoreLocation_ItemId");

            migrationBuilder.AddColumn<string>(
                name: "Relationship",
                table: "UnitOfMeasurementRelationships",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitOneId",
                table: "UnitOfMeasurementRelationships",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemStoreLocation",
                table: "ItemStoreLocation",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasurementRelationships_UnitOneId",
                table: "UnitOfMeasurementRelationships",
                column: "UnitOneId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockTake_ItemStoreLocation_ItemStoreId",
                table: "ItemStockTake",
                column: "ItemStoreId",
                principalTable: "ItemStoreLocation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStoreLocation_Items_ItemId",
                table: "ItemStoreLocation",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStoreLocation_Locations_StoreLocationId",
                table: "ItemStoreLocation",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStoreLocation_Restaurants_RestaurantId",
                table: "ItemStoreLocation",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStoreLocation_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemStoreLocation",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UnitOfMeasurementRelationships_UnitOfMeasurements_UnitOneId",
                table: "UnitOfMeasurementRelationships",
                column: "UnitOneId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UnitOfMeasurementRelationships_UnitOfMeasurements_UnitTwoId",
                table: "UnitOfMeasurementRelationships",
                column: "UnitTwoId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");
        }
    }
}
