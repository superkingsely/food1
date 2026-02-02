using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class transformationitemsedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemTransformations_ItemStoreLocations_ItemStoreId",
                table: "ItemTransformations");

            migrationBuilder.AlterColumn<string>(
                name: "ItemStoreId",
                table: "ItemTransformations",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "ItemId",
                table: "ItemTransformations",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemTransformations_ItemId",
                table: "ItemTransformations",
                column: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemTransformations_Items_ItemId",
                table: "ItemTransformations",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemTransformations_ItemStoreLocations_ItemStoreId",
                table: "ItemTransformations",
                column: "ItemStoreId",
                principalTable: "ItemStoreLocations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemTransformations_Items_ItemId",
                table: "ItemTransformations");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemTransformations_ItemStoreLocations_ItemStoreId",
                table: "ItemTransformations");

            migrationBuilder.DropIndex(
                name: "IX_ItemTransformations_ItemId",
                table: "ItemTransformations");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "ItemTransformations");

            migrationBuilder.AlterColumn<string>(
                name: "ItemStoreId",
                table: "ItemTransformations",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemTransformations_ItemStoreLocations_ItemStoreId",
                table: "ItemTransformations",
                column: "ItemStoreId",
                principalTable: "ItemStoreLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
