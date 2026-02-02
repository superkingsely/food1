using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class orderstockdepletion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSettled",
                table: "StockMovementLogs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "OrderId",
                table: "StockMovementLogs",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockMovementLogs_OrderId",
                table: "StockMovementLogs",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockMovementLogs_Orders_OrderId",
                table: "StockMovementLogs",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockMovementLogs_Orders_OrderId",
                table: "StockMovementLogs");

            migrationBuilder.DropIndex(
                name: "IX_StockMovementLogs_OrderId",
                table: "StockMovementLogs");

            migrationBuilder.DropColumn(
                name: "IsSettled",
                table: "StockMovementLogs");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "StockMovementLogs");
        }
    }
}
