using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class prepareatostaff : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemPreparationAreaId",
                table: "Staff",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Staff_ItemPreparationAreaId",
                table: "Staff",
                column: "ItemPreparationAreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Staff_ItemPreparationAreas_ItemPreparationAreaId",
                table: "Staff",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staff_ItemPreparationAreas_ItemPreparationAreaId",
                table: "Staff");

            migrationBuilder.DropIndex(
                name: "IX_Staff_ItemPreparationAreaId",
                table: "Staff");

            migrationBuilder.DropColumn(
                name: "ItemPreparationAreaId",
                table: "Staff");
        }
    }
}
