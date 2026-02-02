using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class parentpackagetoppings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ToppingRequired",
                table: "Items",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ToppingClassId",
                table: "ItemParents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ToppingRequired",
                table: "ItemParents",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ToppingClassId",
                table: "ItemPackages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ToppingRequired",
                table: "ItemPackages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "StockTeams",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    EmailRecipients = table.Column<List<string>>(type: "text[]", nullable: true),
                    TeamName = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockTeams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockTeams_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemParents_ToppingClassId",
                table: "ItemParents",
                column: "ToppingClassId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_ToppingClassId",
                table: "ItemPackages",
                column: "ToppingClassId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTeams_RestaurantId",
                table: "StockTeams",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackages_ItemClasses_ToppingClassId",
                table: "ItemPackages",
                column: "ToppingClassId",
                principalTable: "ItemClasses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParents_ItemClasses_ToppingClassId",
                table: "ItemParents",
                column: "ToppingClassId",
                principalTable: "ItemClasses",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackages_ItemClasses_ToppingClassId",
                table: "ItemPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParents_ItemClasses_ToppingClassId",
                table: "ItemParents");

            migrationBuilder.DropTable(
                name: "StockTeams");

            migrationBuilder.DropIndex(
                name: "IX_ItemParents_ToppingClassId",
                table: "ItemParents");

            migrationBuilder.DropIndex(
                name: "IX_ItemPackages_ToppingClassId",
                table: "ItemPackages");

            migrationBuilder.DropColumn(
                name: "ToppingRequired",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ToppingClassId",
                table: "ItemParents");

            migrationBuilder.DropColumn(
                name: "ToppingRequired",
                table: "ItemParents");

            migrationBuilder.DropColumn(
                name: "ToppingClassId",
                table: "ItemPackages");

            migrationBuilder.DropColumn(
                name: "ToppingRequired",
                table: "ItemPackages");
        }
    }
}
