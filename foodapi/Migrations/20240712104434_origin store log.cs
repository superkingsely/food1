using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class originstorelog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OriginLocationId",
                table: "DeductionLogs",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeductionLogs_OriginLocationId",
                table: "DeductionLogs",
                column: "OriginLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_DeductionLogs_Locations_OriginLocationId",
                table: "DeductionLogs",
                column: "OriginLocationId",
                principalTable: "Locations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DeductionLogs_Locations_OriginLocationId",
                table: "DeductionLogs");

            migrationBuilder.DropIndex(
                name: "IX_DeductionLogs_OriginLocationId",
                table: "DeductionLogs");

            migrationBuilder.DropColumn(
                name: "OriginLocationId",
                table: "DeductionLogs");
        }
    }
}
