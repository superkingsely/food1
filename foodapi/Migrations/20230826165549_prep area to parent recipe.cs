using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class prepareatoparentrecipe : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemPreparationAreaId",
                table: "ParentRecipes",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ParentRecipes_ItemPreparationAreaId",
                table: "ParentRecipes",
                column: "ItemPreparationAreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ParentRecipes_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ParentRecipes",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParentRecipes_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ParentRecipes");

            migrationBuilder.DropIndex(
                name: "IX_ParentRecipes_ItemPreparationAreaId",
                table: "ParentRecipes");

            migrationBuilder.DropColumn(
                name: "ItemPreparationAreaId",
                table: "ParentRecipes");
        }
    }
}
