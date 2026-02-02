using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class itemunittodecimal : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Unit",
                table: "Items",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateTable(
                name: "ItemRecipeComponentBody",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: false),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: false),
                    Quantity = table.Column<double>(type: "double precision", nullable: false),
                    Unit = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemRecipeComponentBody", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemRecipeComponentBody_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemRecipeComponentBody_UnitOfMeasurements_UnitOfMeasuremen~",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemRecipeComponents",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemBodyId = table.Column<string>(type: "text", nullable: true),
                    ItemRecipeId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemRecipeComponents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemRecipeComponents_ItemRecipeComponentBody_ItemBodyId",
                        column: x => x.ItemBodyId,
                        principalTable: "ItemRecipeComponentBody",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemRecipeComponents_ItemRecipes_ItemRecipeId",
                        column: x => x.ItemRecipeId,
                        principalTable: "ItemRecipes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipeComponentBody_ItemId",
                table: "ItemRecipeComponentBody",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipeComponentBody_UnitOfMeasurementId",
                table: "ItemRecipeComponentBody",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipeComponents_ItemBodyId",
                table: "ItemRecipeComponents",
                column: "ItemBodyId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipeComponents_ItemRecipeId",
                table: "ItemRecipeComponents",
                column: "ItemRecipeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemRecipeComponents");

            migrationBuilder.DropTable(
                name: "ItemRecipeComponentBody");

            migrationBuilder.AlterColumn<int>(
                name: "Unit",
                table: "Items",
                type: "integer",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");
        }
    }
}
