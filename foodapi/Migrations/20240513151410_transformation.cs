using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class transformation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TransformationId",
                table: "StockLogs",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Transformation",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: false),
                    TRID = table.Column<string>(type: "text", nullable: true),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    RecipeId = table.Column<string>(type: "text", nullable: false),
                    StoreLocationId = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: true),
                    Cost = table.Column<double>(type: "double precision", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: true),
                    DateAccepted = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transformation_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Transformation_Items_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Transformation_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Transformation_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Transformation_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemTransformation",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemStoreId = table.Column<string>(type: "text", nullable: false),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: false),
                    TransformationId = table.Column<string>(type: "text", nullable: false),
                    CostPer = table.Column<double>(type: "double precision", nullable: false),
                    Quantity = table.Column<double>(type: "double precision", nullable: false),
                    Waste = table.Column<double>(type: "double precision", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemTransformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemTransformation_ItemStoreLocations_ItemStoreId",
                        column: x => x.ItemStoreId,
                        principalTable: "ItemStoreLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemTransformation_Transformation_TransformationId",
                        column: x => x.TransformationId,
                        principalTable: "Transformation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemTransformation_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockLogs_TransformationId",
                table: "StockLogs",
                column: "TransformationId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemTransformation_ItemStoreId",
                table: "ItemTransformation",
                column: "ItemStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemTransformation_TransformationId",
                table: "ItemTransformation",
                column: "TransformationId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemTransformation_UnitOfMeasurementId",
                table: "ItemTransformation",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_Transformation_RecipeId",
                table: "Transformation",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Transformation_RestaurantId",
                table: "Transformation",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_Transformation_RevenueCenterId",
                table: "Transformation",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_Transformation_StoreLocationId",
                table: "Transformation",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Transformation_UserId",
                table: "Transformation",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockLogs_Transformation_TransformationId",
                table: "StockLogs",
                column: "TransformationId",
                principalTable: "Transformation",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockLogs_Transformation_TransformationId",
                table: "StockLogs");

            migrationBuilder.DropTable(
                name: "ItemTransformation");

            migrationBuilder.DropTable(
                name: "Transformation");

            migrationBuilder.DropIndex(
                name: "IX_StockLogs_TransformationId",
                table: "StockLogs");

            migrationBuilder.DropColumn(
                name: "TransformationId",
                table: "StockLogs");
        }
    }
}
