using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class pricelistorders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PriceList",
                table: "Orders",
                newName: "PriceListId");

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_PriceLists_PriceListId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_PriceListId",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "PriceListId",
                table: "Orders",
                newName: "PriceList");
        }
    }
}
