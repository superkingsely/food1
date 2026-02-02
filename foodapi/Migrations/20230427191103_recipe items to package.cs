using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class recipeitemstopackage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PackageRecipeItem",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    ItemRecipeId = table.Column<string>(type: "text", nullable: true),
                    Unit = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    ItemPackageId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageRecipeItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackageRecipeItem_ItemPackages_ItemPackageId",
                        column: x => x.ItemPackageId,
                        principalTable: "ItemPackages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PackageRecipeItem_ItemRecipes_ItemRecipeId",
                        column: x => x.ItemRecipeId,
                        principalTable: "ItemRecipes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PackageRecipeItem_ItemPackageId",
                table: "PackageRecipeItem",
                column: "ItemPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageRecipeItem_ItemRecipeId",
                table: "PackageRecipeItem",
                column: "ItemRecipeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PackageRecipeItem");
        }
    }
}
