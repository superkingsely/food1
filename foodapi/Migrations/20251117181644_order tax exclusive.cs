using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class ordertaxexclusive : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "TaxExclusive",
                table: "Orders",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaxExclusive",
                table: "Orders");
        }
    }
}
