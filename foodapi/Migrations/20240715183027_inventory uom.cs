using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class inventoryuom : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InventoryUOMId",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_InventoryUOMId",
                table: "Items",
                column: "InventoryUOMId");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_UnitOfMeasurements_InventoryUOMId",
                table: "Items",
                column: "InventoryUOMId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_UnitOfMeasurements_InventoryUOMId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_InventoryUOMId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "InventoryUOMId",
                table: "Items");
        }
    }
}
