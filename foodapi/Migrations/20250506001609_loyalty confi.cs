using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class loyaltyconfi : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiryDate",
                table: "Loyalties",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "LoyaltyConfigs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    LoyaltyValue = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoyaltyConfigs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoyaltyConfigs_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LoyaltyRevs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: true),
                    PointsToAllocate = table.Column<decimal>(type: "numeric", nullable: false),
                    LoyaltyConfigId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoyaltyRevs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoyaltyRevs_LoyaltyConfigs_LoyaltyConfigId",
                        column: x => x.LoyaltyConfigId,
                        principalTable: "LoyaltyConfigs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LoyaltyRevs_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyConfigs_RestaurantId",
                table: "LoyaltyConfigs",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyRevs_LoyaltyConfigId",
                table: "LoyaltyRevs",
                column: "LoyaltyConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyRevs_RevenueCenterId",
                table: "LoyaltyRevs",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoyaltyRevs");

            migrationBuilder.DropTable(
                name: "LoyaltyConfigs");

            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "Loyalties");
        }
    }
}
