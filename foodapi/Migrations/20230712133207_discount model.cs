using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class discountmodel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiscountCodes_Admins_CreatedById",
                table: "DiscountCodes");

            migrationBuilder.AddColumn<bool>(
                name: "CanExpire",
                table: "DiscountCodes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasUseCountLimit",
                table: "DiscountCodes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "UseCountLimit",
                table: "DiscountCodes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_DiscountCodes_Staff_CreatedById",
                table: "DiscountCodes",
                column: "CreatedById",
                principalTable: "Staff",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiscountCodes_Staff_CreatedById",
                table: "DiscountCodes");

            migrationBuilder.DropColumn(
                name: "CanExpire",
                table: "DiscountCodes");

            migrationBuilder.DropColumn(
                name: "HasUseCountLimit",
                table: "DiscountCodes");

            migrationBuilder.DropColumn(
                name: "UseCountLimit",
                table: "DiscountCodes");

            migrationBuilder.AddForeignKey(
                name: "FK_DiscountCodes_Admins_CreatedById",
                table: "DiscountCodes",
                column: "CreatedById",
                principalTable: "Admins",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
