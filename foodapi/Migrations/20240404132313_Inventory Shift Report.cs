using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class InventoryShiftReport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InventoryShifts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Purchase = table.Column<double>(type: "double precision", nullable: false),
                    Received = table.Column<double>(type: "double precision", nullable: false),
                    TransferIn = table.Column<double>(type: "double precision", nullable: false),
                    TransferOut = table.Column<double>(type: "double precision", nullable: false),
                    Waste = table.Column<double>(type: "double precision", nullable: false),
                    QuantitySold = table.Column<double>(type: "double precision", nullable: false),
                    Activity = table.Column<string>(type: "text", nullable: true),
                    Reason = table.Column<string>(type: "text", nullable: true),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    StoreLocationId = table.Column<string>(type: "text", nullable: true),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: true),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    OpeningQuantity = table.Column<double>(type: "double precision", nullable: false),
                    ClosingExpected = table.Column<double>(type: "double precision", nullable: false),
                    ClosingActual = table.Column<double>(type: "double precision", nullable: false),
                    Variance = table.Column<double>(type: "double precision", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryShifts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryShifts_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InventoryShifts_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InventoryShifts_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InventoryShifts_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ShiftReports",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Purchase = table.Column<double>(type: "double precision", nullable: false),
                    Received = table.Column<double>(type: "double precision", nullable: false),
                    TransferIn = table.Column<double>(type: "double precision", nullable: false),
                    TransferOut = table.Column<double>(type: "double precision", nullable: false),
                    Waste = table.Column<double>(type: "double precision", nullable: false),
                    QuantitySold = table.Column<double>(type: "double precision", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: true),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    StoreLocationId = table.Column<string>(type: "text", nullable: true),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: true),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    OpeningQuantity = table.Column<double>(type: "double precision", nullable: false),
                    ClosingExpected = table.Column<double>(type: "double precision", nullable: false),
                    ClosingActual = table.Column<double>(type: "double precision", nullable: false),
                    Variance = table.Column<double>(type: "double precision", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShiftReports_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ShiftReports_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ShiftReports_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ShiftReports_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryShifts_ItemId",
                table: "InventoryShifts",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryShifts_RestaurantId",
                table: "InventoryShifts",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryShifts_StoreLocationId",
                table: "InventoryShifts",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryShifts_UnitOfMeasurementId",
                table: "InventoryShifts",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftReports_ItemId",
                table: "ShiftReports",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftReports_RestaurantId",
                table: "ShiftReports",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftReports_StoreLocationId",
                table: "ShiftReports",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftReports_UnitOfMeasurementId",
                table: "ShiftReports",
                column: "UnitOfMeasurementId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryShifts");

            migrationBuilder.DropTable(
                name: "ShiftReports");
        }
    }
}
