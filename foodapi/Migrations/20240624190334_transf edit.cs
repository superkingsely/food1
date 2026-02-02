using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class transfedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovedById",
                table: "Transformations",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transformations_ApprovedById",
                table: "Transformations",
                column: "ApprovedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Transformations_AspNetUsers_ApprovedById",
                table: "Transformations",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transformations_AspNetUsers_ApprovedById",
                table: "Transformations");

            migrationBuilder.DropIndex(
                name: "IX_Transformations_ApprovedById",
                table: "Transformations");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "Transformations");
        }
    }
}
