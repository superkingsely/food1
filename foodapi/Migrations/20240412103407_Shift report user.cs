using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class Shiftreportuser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StaffId",
                table: "ShiftReports",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShiftReports_StaffId",
                table: "ShiftReports",
                column: "StaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftReports_Staff_StaffId",
                table: "ShiftReports",
                column: "StaffId",
                principalTable: "Staff",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftReports_Staff_StaffId",
                table: "ShiftReports");

            migrationBuilder.DropIndex(
                name: "IX_ShiftReports_StaffId",
                table: "ShiftReports");

            migrationBuilder.DropColumn(
                name: "StaffId",
                table: "ShiftReports");
        }
    }
}
