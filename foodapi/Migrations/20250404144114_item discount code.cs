using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class itemdiscountcode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodeId",
                table: "ItemOrders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountAmount",
                table: "ItemOrders",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "DiscountCode",
                table: "ItemOrders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDiscounted",
                table: "ItemOrders",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ItemOrders_CodeId",
                table: "ItemOrders",
                column: "CodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_DiscountCodes_CodeId",
                table: "ItemOrders",
                column: "CodeId",
                principalTable: "DiscountCodes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_DiscountCodes_CodeId",
                table: "ItemOrders");

            migrationBuilder.DropIndex(
                name: "IX_ItemOrders_CodeId",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "CodeId",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "DiscountCode",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "IsDiscounted",
                table: "ItemOrders");
        }
    }
}
