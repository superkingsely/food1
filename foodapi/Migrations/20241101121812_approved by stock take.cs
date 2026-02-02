using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class approvedbystocktake : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovedById",
                table: "StockTakes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectedById",
                table: "StockTakes",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockTakes_ApprovedById",
                table: "StockTakes",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockTakes_RejectedById",
                table: "StockTakes",
                column: "RejectedById");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTakes_AspNetUsers_ApprovedById",
                table: "StockTakes",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTakes_AspNetUsers_RejectedById",
                table: "StockTakes",
                column: "RejectedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockTakes_AspNetUsers_ApprovedById",
                table: "StockTakes");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTakes_AspNetUsers_RejectedById",
                table: "StockTakes");

            migrationBuilder.DropIndex(
                name: "IX_StockTakes_ApprovedById",
                table: "StockTakes");

            migrationBuilder.DropIndex(
                name: "IX_StockTakes_RejectedById",
                table: "StockTakes");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "StockTakes");

            migrationBuilder.DropColumn(
                name: "RejectedById",
                table: "StockTakes");
        }
    }
}
