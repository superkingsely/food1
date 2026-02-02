using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class newshiftreport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovedById",
                table: "ShiftReports",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectedById",
                table: "ShiftReports",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShiftReports_ApprovedById",
                table: "ShiftReports",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftReports_RejectedById",
                table: "ShiftReports",
                column: "RejectedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftReports_Staff_ApprovedById",
                table: "ShiftReports",
                column: "ApprovedById",
                principalTable: "Staff",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftReports_Staff_RejectedById",
                table: "ShiftReports",
                column: "RejectedById",
                principalTable: "Staff",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftReports_Staff_ApprovedById",
                table: "ShiftReports");

            migrationBuilder.DropForeignKey(
                name: "FK_ShiftReports_Staff_RejectedById",
                table: "ShiftReports");

            migrationBuilder.DropIndex(
                name: "IX_ShiftReports_ApprovedById",
                table: "ShiftReports");

            migrationBuilder.DropIndex(
                name: "IX_ShiftReports_RejectedById",
                table: "ShiftReports");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "ShiftReports");

            migrationBuilder.DropColumn(
                name: "RejectedById",
                table: "ShiftReports");
        }
    }
}
