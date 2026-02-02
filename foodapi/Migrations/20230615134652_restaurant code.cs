using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class restaurantcode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Restaurants",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "StockRequests",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RequestedById = table.Column<string>(type: "text", nullable: true),
                    RequestDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SubmittedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    VendorId = table.Column<string>(type: "text", nullable: true),
                    DeliveryLocationId = table.Column<string>(type: "text", nullable: true),
                    SenderLocationId = table.Column<string>(type: "text", nullable: true),
                    SenderRestaurantId = table.Column<string>(type: "text", nullable: true),
                    RequisitionType = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: true),
                    ApprovedById = table.Column<string>(type: "text", nullable: true),
                    DateAccepted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DateRejected = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Remark = table.Column<string>(type: "text", nullable: true),
                    IsAccepted = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockRequests_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockRequests_AspNetUsers_RequestedById",
                        column: x => x.RequestedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockRequests_Locations_DeliveryLocationId",
                        column: x => x.DeliveryLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockRequests_Locations_SenderLocationId",
                        column: x => x.SenderLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockRequests_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockRequests_Restaurants_SenderRestaurantId",
                        column: x => x.SenderRestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockRequests_Vendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "Vendors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemRequests",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: true),
                    QuantityDesired = table.Column<int>(type: "integer", nullable: false),
                    StockRequestId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemRequests_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemRequests_StockRequests_StockRequestId",
                        column: x => x.StockRequestId,
                        principalTable: "StockRequests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemRequests_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemRequests_ItemId",
                table: "ItemRequests",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRequests_StockRequestId",
                table: "ItemRequests",
                column: "StockRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRequests_UnitOfMeasurementId",
                table: "ItemRequests",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequests_ApprovedById",
                table: "StockRequests",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequests_DeliveryLocationId",
                table: "StockRequests",
                column: "DeliveryLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequests_RequestedById",
                table: "StockRequests",
                column: "RequestedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequests_RestaurantId",
                table: "StockRequests",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequests_SenderLocationId",
                table: "StockRequests",
                column: "SenderLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequests_SenderRestaurantId",
                table: "StockRequests",
                column: "SenderRestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequests_VendorId",
                table: "StockRequests",
                column: "VendorId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemRequests");

            migrationBuilder.DropTable(
                name: "StockRequests");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Restaurants");
        }
    }
}
