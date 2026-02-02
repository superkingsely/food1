using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class deductionreport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "StockMovementLogs",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "OpeningQuantity",
                table: "StockMovementLogs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "StockMovementLogs");

            migrationBuilder.DropColumn(
                name: "OpeningQuantity",
                table: "StockMovementLogs");
        }
    }
}
