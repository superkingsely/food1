using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class combineadminstaff : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staff_ItemPreparationAreas_ItemPreparationAreaId",
                table: "Staff");

            migrationBuilder.DropIndex(
                name: "IX_Staff_ItemPreparationAreaId",
                table: "Staff");

            migrationBuilder.DropColumn(
                name: "HashedPassword",
                table: "Staff");

            migrationBuilder.RenameColumn(
                name: "ItemPreparationAreaId",
                table: "Staff",
                newName: "UserName");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "Staff",
                newName: "ItemPreparationAreaId");

            migrationBuilder.AddColumn<string>(
                name: "HashedPassword",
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
    }
}
