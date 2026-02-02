using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class FoodCostReports : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FoodCostReports",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    TransferIn = table.Column<double>(type: "double precision", nullable: false),
                    TransferOut = table.Column<double>(type: "double precision", nullable: false),
                    Usage = table.Column<double>(type: "double precision", nullable: false),
                    Waste = table.Column<double>(type: "double precision", nullable: false),
                    QuantitySold = table.Column<double>(type: "double precision", nullable: false),
                    Activity = table.Column<string>(type: "text", nullable: true),
                    Reason = table.Column<string>(type: "text", nullable: true),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    StoreLocationId = table.Column<string>(type: "text", nullable: true),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: true),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    PricePerUnit = table.Column<double>(type: "double precision", nullable: false),
                    PricePerItem = table.Column<double>(type: "double precision", nullable: false),
                    TotalAmountSold = table.Column<double>(type: "double precision", nullable: false),
                    OpeningQuantity = table.Column<double>(type: "double precision", nullable: false),
                    ClosingExpected = table.Column<double>(type: "double precision", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: true),
                    ShiftStart = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ShiftEnd = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodCostReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FoodCostReports_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FoodCostReports_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FoodCostReports_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FoodCostReports_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FoodCosts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    TransferIn = table.Column<double>(type: "double precision", nullable: false),
                    TransferOut = table.Column<double>(type: "double precision", nullable: false),
                    Usage = table.Column<double>(type: "double precision", nullable: false),
                    Waste = table.Column<double>(type: "double precision", nullable: false),
                    QuantitySold = table.Column<double>(type: "double precision", nullable: false),
                    Activity = table.Column<string>(type: "text", nullable: true),
                    Reason = table.Column<string>(type: "text", nullable: true),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    StoreLocationId = table.Column<string>(type: "text", nullable: true),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: true),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    PricePerUnit = table.Column<double>(type: "double precision", nullable: false),
                    PricePerItem = table.Column<double>(type: "double precision", nullable: false),
                    TotalAmountSold = table.Column<double>(type: "double precision", nullable: false),
                    OpeningQuantity = table.Column<double>(type: "double precision", nullable: false),
                    ClosingExpected = table.Column<double>(type: "double precision", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodCosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FoodCosts_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FoodCosts_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FoodCosts_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FoodCosts_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FoodCostReports_ItemId",
                table: "FoodCostReports",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodCostReports_RestaurantId",
                table: "FoodCostReports",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodCostReports_StoreLocationId",
                table: "FoodCostReports",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodCostReports_UnitOfMeasurementId",
                table: "FoodCostReports",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodCosts_ItemId",
                table: "FoodCosts",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodCosts_RestaurantId",
                table: "FoodCosts",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodCosts_StoreLocationId",
                table: "FoodCosts",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodCosts_UnitOfMeasurementId",
                table: "FoodCosts",
                column: "UnitOfMeasurementId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FoodCostReports");

            migrationBuilder.DropTable(
                name: "FoodCosts");
        }
    }
}
