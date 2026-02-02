using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class itemordermodeledit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SellingPrice",
                table: "ItemOrders",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "CostPrice",
                table: "ItemOrders",
                newName: "Amount");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Price",
                table: "ItemOrders",
                newName: "SellingPrice");

            migrationBuilder.RenameColumn(
                name: "Amount",
                table: "ItemOrders",
                newName: "CostPrice");
        }
    }
}
