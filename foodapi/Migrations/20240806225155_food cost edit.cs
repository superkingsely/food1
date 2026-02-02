using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class foodcostedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ReceiptQuantity",
                table: "FoodCosts",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReceiptQuantity",
                table: "FoodCosts");
        }
    }
}
