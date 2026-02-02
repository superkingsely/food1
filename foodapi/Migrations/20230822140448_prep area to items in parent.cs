using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class prepareatoitemsinparent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemPreparationAreaId",
                table: "PackageItems",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemPreparationAreaId",
                table: "ItemParentBodies",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackageItems_ItemPreparationAreaId",
                table: "PackageItems",
                column: "ItemPreparationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParentBodies_ItemPreparationAreaId",
                table: "ItemParentBodies",
                column: "ItemPreparationAreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParentBodies_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemParentBodies",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageItems_ItemPreparationAreas_ItemPreparationAreaId",
                table: "PackageItems",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemParentBodies_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemParentBodies");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageItems_ItemPreparationAreas_ItemPreparationAreaId",
                table: "PackageItems");

            migrationBuilder.DropIndex(
                name: "IX_PackageItems_ItemPreparationAreaId",
                table: "PackageItems");

            migrationBuilder.DropIndex(
                name: "IX_ItemParentBodies_ItemPreparationAreaId",
                table: "ItemParentBodies");

            migrationBuilder.DropColumn(
                name: "ItemPreparationAreaId",
                table: "PackageItems");

            migrationBuilder.DropColumn(
                name: "ItemPreparationAreaId",
                table: "ItemParentBodies");
        }
    }
}
