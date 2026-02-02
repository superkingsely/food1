using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class PrinterId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PrinterIp",
                table: "PrepAreas",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrinterIp",
                table: "ItemPreparationAreas",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrinterIp",
                table: "PrepAreas");

            migrationBuilder.DropColumn(
                name: "PrinterIp",
                table: "ItemPreparationAreas");
        }
    }
}
