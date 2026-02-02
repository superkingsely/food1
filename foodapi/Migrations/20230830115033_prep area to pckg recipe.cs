using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class prepareatopckgrecipe : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemPreparationAreaId",
                table: "PackageRecipeItem",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackageRecipeItem_ItemPreparationAreaId",
                table: "PackageRecipeItem",
                column: "ItemPreparationAreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageRecipeItem_ItemPreparationAreas_ItemPreparationAreaId",
                table: "PackageRecipeItem",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PackageRecipeItem_ItemPreparationAreas_ItemPreparationAreaId",
                table: "PackageRecipeItem");

            migrationBuilder.DropIndex(
                name: "IX_PackageRecipeItem_ItemPreparationAreaId",
                table: "PackageRecipeItem");

            migrationBuilder.DropColumn(
                name: "ItemPreparationAreaId",
                table: "PackageRecipeItem");
        }
    }
}
