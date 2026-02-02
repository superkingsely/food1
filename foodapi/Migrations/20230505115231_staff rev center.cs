using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class staffrevcenter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staff_RevenueCenters_RevenueCenterId",
                table: "Staff");

            migrationBuilder.AlterColumn<string>(
                name: "RevenueCenterId",
                table: "Staff",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddForeignKey(
                name: "FK_Staff_RevenueCenters_RevenueCenterId",
                table: "Staff",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staff_RevenueCenters_RevenueCenterId",
                table: "Staff");

            migrationBuilder.AlterColumn<string>(
                name: "RevenueCenterId",
                table: "Staff",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Staff_RevenueCenters_RevenueCenterId",
                table: "Staff",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
