using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class itemrecipes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemRecipeId",
                table: "RecipeItems",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ItemRecipes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: true),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Unit = table.Column<int>(type: "integer", nullable: false),
                    ItemType = table.Column<string>(type: "text", nullable: true),
                    ItemGroup = table.Column<string>(type: "text", nullable: true),
                    ItemClassId = table.Column<string>(type: "text", nullable: true),
                    ItemPreparationAreaId = table.Column<string>(type: "text", nullable: true),
                    CostPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    TaxId = table.Column<string>(type: "text", nullable: true),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemRecipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemRecipes_ItemClasses_ItemClassId",
                        column: x => x.ItemClassId,
                        principalTable: "ItemClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemRecipes_ItemPreparationAreas_ItemPreparationAreaId",
                        column: x => x.ItemPreparationAreaId,
                        principalTable: "ItemPreparationAreas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemRecipes_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemRecipes_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemRecipes_Taxes_TaxId",
                        column: x => x.TaxId,
                        principalTable: "Taxes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemRecipes_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemRecipeSources",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    SourceId = table.Column<string>(type: "text", nullable: false),
                    ItemRecipeId = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemRecipeSources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemRecipeSources_ItemRecipes_ItemRecipeId",
                        column: x => x.ItemRecipeId,
                        principalTable: "ItemRecipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemRecipeSources_Sources_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecipeItems_ItemRecipeId",
                table: "RecipeItems",
                column: "ItemRecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipes_ItemClassId",
                table: "ItemRecipes",
                column: "ItemClassId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipes_ItemPreparationAreaId",
                table: "ItemRecipes",
                column: "ItemPreparationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipes_RestaurantId",
                table: "ItemRecipes",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipes_RevenueCenterId",
                table: "ItemRecipes",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipes_TaxId",
                table: "ItemRecipes",
                column: "TaxId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipes_UnitOfMeasurementId",
                table: "ItemRecipes",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipeSources_ItemRecipeId",
                table: "ItemRecipeSources",
                column: "ItemRecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipeSources_SourceId",
                table: "ItemRecipeSources",
                column: "SourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeItems_ItemRecipes_ItemRecipeId",
                table: "RecipeItems",
                column: "ItemRecipeId",
                principalTable: "ItemRecipes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeItems_ItemRecipes_ItemRecipeId",
                table: "RecipeItems");

            migrationBuilder.DropTable(
                name: "ItemRecipeSources");

            migrationBuilder.DropTable(
                name: "ItemRecipes");

            migrationBuilder.DropIndex(
                name: "IX_RecipeItems_ItemRecipeId",
                table: "RecipeItems");

            migrationBuilder.DropColumn(
                name: "ItemRecipeId",
                table: "RecipeItems");
        }
    }
}
