using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class SlideImageItems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SlideImage",
                table: "ItemParents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SlideImage",
                table: "ItemPackages",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SlideImage",
                table: "ItemParents");

            migrationBuilder.DropColumn(
                name: "SlideImage",
                table: "ItemPackages");
        }
    }
}
