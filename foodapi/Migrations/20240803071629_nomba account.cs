using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class nombaaccount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NombaAccounts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: false),
                    AccountId = table.Column<string>(type: "text", nullable: true),
                    ClientId = table.Column<string>(type: "text", nullable: true),
                    ClientSecret = table.Column<string>(type: "text", nullable: true),
                    IsSubAccount = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NombaAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NombaAccounts_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "nombaRevenueCenters",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    NombaAccountId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nombaRevenueCenters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_nombaRevenueCenters_NombaAccounts_NombaAccountId",
                        column: x => x.NombaAccountId,
                        principalTable: "NombaAccounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_nombaRevenueCenters_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NombaAccounts_RestaurantId",
                table: "NombaAccounts",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_nombaRevenueCenters_NombaAccountId",
                table: "nombaRevenueCenters",
                column: "NombaAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_nombaRevenueCenters_RevenueCenterId",
                table: "nombaRevenueCenters",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "nombaRevenueCenters");

            migrationBuilder.DropTable(
                name: "NombaAccounts");
        }
    }
}
