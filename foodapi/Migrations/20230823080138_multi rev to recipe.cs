using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class multirevtorecipe : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemRecipes_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemRecipes");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemRecipes_RevenueCenters_RevenueCenterId",
                table: "ItemRecipes");

            migrationBuilder.DropIndex(
                name: "IX_ItemRecipes_ItemPreparationAreaId",
                table: "ItemRecipes");

            migrationBuilder.DropIndex(
                name: "IX_ItemRecipes_RevenueCenterId",
                table: "ItemRecipes");

            migrationBuilder.DropColumn(
                name: "ItemPreparationAreaId",
                table: "ItemRecipes");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "ItemRecipes");

            migrationBuilder.CreateTable(
                name: "RecipeAreas",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemPreparationAreaId = table.Column<string>(type: "text", nullable: true),
                    ItemRecipeId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeAreas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeAreas_ItemPreparationAreas_ItemPreparationAreaId",
                        column: x => x.ItemPreparationAreaId,
                        principalTable: "ItemPreparationAreas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RecipeAreas_ItemRecipes_ItemRecipeId",
                        column: x => x.ItemRecipeId,
                        principalTable: "ItemRecipes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RecipeRevCenters",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    ItemRecipeId = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeRevCenters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeRevCenters_ItemRecipes_ItemRecipeId",
                        column: x => x.ItemRecipeId,
                        principalTable: "ItemRecipes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RecipeRevCenters_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecipeAreas_ItemPreparationAreaId",
                table: "RecipeAreas",
                column: "ItemPreparationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeAreas_ItemRecipeId",
                table: "RecipeAreas",
                column: "ItemRecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeRevCenters_ItemRecipeId",
                table: "RecipeRevCenters",
                column: "ItemRecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeRevCenters_RevenueCenterId",
                table: "RecipeRevCenters",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecipeAreas");

            migrationBuilder.DropTable(
                name: "RecipeRevCenters");

            migrationBuilder.AddColumn<string>(
                name: "ItemPreparationAreaId",
                table: "ItemRecipes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "ItemRecipes",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipes_ItemPreparationAreaId",
                table: "ItemRecipes",
                column: "ItemPreparationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipes_RevenueCenterId",
                table: "ItemRecipes",
                column: "RevenueCenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemRecipes_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemRecipes",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemRecipes_RevenueCenters_RevenueCenterId",
                table: "ItemRecipes",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");
        }
    }
}
