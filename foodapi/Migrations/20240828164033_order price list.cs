using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class orderpricelist : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_PriceLists_PriceListId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_PriceListId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PriceListId",
                table: "Orders");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PriceListId",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PriceListId",
                table: "Orders",
                column: "PriceListId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_PriceLists_PriceListId",
                table: "Orders",
                column: "PriceListId",
                principalTable: "PriceLists",
                principalColumn: "Id");
        }
    }
}
