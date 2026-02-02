using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class packageparentdiscount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemPackageId",
                table: "DiscountItems",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemParentId",
                table: "DiscountItems",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiscountItems_ItemPackageId",
                table: "DiscountItems",
                column: "ItemPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_DiscountItems_ItemParentId",
                table: "DiscountItems",
                column: "ItemParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_DiscountItems_ItemPackages_ItemPackageId",
                table: "DiscountItems",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DiscountItems_ItemParents_ItemParentId",
                table: "DiscountItems",
                column: "ItemParentId",
                principalTable: "ItemParents",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiscountItems_ItemPackages_ItemPackageId",
                table: "DiscountItems");

            migrationBuilder.DropForeignKey(
                name: "FK_DiscountItems_ItemParents_ItemParentId",
                table: "DiscountItems");

            migrationBuilder.DropIndex(
                name: "IX_DiscountItems_ItemPackageId",
                table: "DiscountItems");

            migrationBuilder.DropIndex(
                name: "IX_DiscountItems_ItemParentId",
                table: "DiscountItems");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "DiscountItems");

            migrationBuilder.DropColumn(
                name: "ItemParentId",
                table: "DiscountItems");
        }
    }
}
