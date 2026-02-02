using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class itemclasstoorderitem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsStockAdjusted",
                table: "StockTakes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ItemClassId",
                table: "ItemOrders",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemOrders_ItemClassId",
                table: "ItemOrders",
                column: "ItemClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_ItemClasses_ItemClassId",
                table: "ItemOrders",
                column: "ItemClassId",
                principalTable: "ItemClasses",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_ItemClasses_ItemClassId",
                table: "ItemOrders");

            migrationBuilder.DropIndex(
                name: "IX_ItemOrders_ItemClassId",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "IsStockAdjusted",
                table: "StockTakes");

            migrationBuilder.DropColumn(
                name: "ItemClassId",
                table: "ItemOrders");
        }
    }
}
