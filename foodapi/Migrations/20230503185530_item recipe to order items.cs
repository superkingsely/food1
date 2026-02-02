using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class itemrecipetoorderitems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemRecipeId",
                table: "ItemOrders",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemOrders_ItemRecipeId",
                table: "ItemOrders",
                column: "ItemRecipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_ItemRecipes_ItemRecipeId",
                table: "ItemOrders",
                column: "ItemRecipeId",
                principalTable: "ItemRecipes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_ItemRecipes_ItemRecipeId",
                table: "ItemOrders");

            migrationBuilder.DropIndex(
                name: "IX_ItemOrders_ItemRecipeId",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "ItemRecipeId",
                table: "ItemOrders");
        }
    }
}
