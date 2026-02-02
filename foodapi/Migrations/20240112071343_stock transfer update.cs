using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class stocktransferupdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "StockTransfer",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockTransfer_UserId",
                table: "StockTransfer",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransfer_AspNetUsers_UserId",
                table: "StockTransfer",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockTransfer_AspNetUsers_UserId",
                table: "StockTransfer");

            migrationBuilder.DropIndex(
                name: "IX_StockTransfer_UserId",
                table: "StockTransfer");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "StockTransfer");
        }
    }
}
