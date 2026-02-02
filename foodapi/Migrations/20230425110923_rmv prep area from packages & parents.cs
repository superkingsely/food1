using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class rmvprepareafrompackagesparents : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackages_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParents_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemParents");

            migrationBuilder.DropIndex(
                name: "IX_ItemParents_ItemPreparationAreaId",
                table: "ItemParents");

            migrationBuilder.DropIndex(
                name: "IX_ItemPackages_ItemPreparationAreaId",
                table: "ItemPackages");

            migrationBuilder.DropColumn(
                name: "ItemPreparationAreaId",
                table: "ItemParents");

            migrationBuilder.DropColumn(
                name: "ItemPreparationAreaId",
                table: "ItemPackages");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemPreparationAreaId",
                table: "ItemParents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemPreparationAreaId",
                table: "ItemPackages",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemParents_ItemPreparationAreaId",
                table: "ItemParents",
                column: "ItemPreparationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_ItemPreparationAreaId",
                table: "ItemPackages",
                column: "ItemPreparationAreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackages_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemPackages",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParents_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemParents",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");
        }
    }
}
