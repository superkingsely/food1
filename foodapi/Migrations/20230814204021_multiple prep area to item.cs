using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class multipleprepareatoitem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_ItemPreparationAreas_ItemPreparationAreaId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_ItemPreparationAreaId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ItemPreparationAreaId",
                table: "Items");

            migrationBuilder.CreateTable(
                name: "PrepAreas",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemPreparationAreaId = table.Column<string>(type: "text", nullable: true),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrepAreas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrepAreas_ItemPreparationAreas_ItemPreparationAreaId",
                        column: x => x.ItemPreparationAreaId,
                        principalTable: "ItemPreparationAreas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PrepAreas_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrepAreas_ItemId",
                table: "PrepAreas",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PrepAreas_ItemPreparationAreaId",
                table: "PrepAreas",
                column: "ItemPreparationAreaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrepAreas");

            migrationBuilder.AddColumn<string>(
                name: "ItemPreparationAreaId",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_ItemPreparationAreaId",
                table: "Items",
                column: "ItemPreparationAreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_ItemPreparationAreas_ItemPreparationAreaId",
                table: "Items",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");
        }
    }
}
