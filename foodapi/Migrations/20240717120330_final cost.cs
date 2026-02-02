using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class finalcost : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ClosingActual",
                table: "FoodCostReports",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "FinalCostId",
                table: "FoodCostReports",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Variance",
                table: "FoodCostReports",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.CreateTable(
                name: "FinalCosts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    StoreLocationId = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: true),
                    ShiftStart = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ShiftEnd = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalCosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalCosts_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FinalCosts_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FoodCostReports_FinalCostId",
                table: "FoodCostReports",
                column: "FinalCostId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalCosts_RestaurantId",
                table: "FinalCosts",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalCosts_StoreLocationId",
                table: "FinalCosts",
                column: "StoreLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_FoodCostReports_FinalCosts_FinalCostId",
                table: "FoodCostReports",
                column: "FinalCostId",
                principalTable: "FinalCosts",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodCostReports_FinalCosts_FinalCostId",
                table: "FoodCostReports");

            migrationBuilder.DropTable(
                name: "FinalCosts");

            migrationBuilder.DropIndex(
                name: "IX_FoodCostReports_FinalCostId",
                table: "FoodCostReports");

            migrationBuilder.DropColumn(
                name: "ClosingActual",
                table: "FoodCostReports");

            migrationBuilder.DropColumn(
                name: "FinalCostId",
                table: "FoodCostReports");

            migrationBuilder.DropColumn(
                name: "Variance",
                table: "FoodCostReports");
        }
    }
}
