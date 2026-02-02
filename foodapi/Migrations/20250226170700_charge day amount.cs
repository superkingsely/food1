using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class chargedayamount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargeOrders_ChargeTypes_ChargeTypeId",
                table: "ChargeOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderCharges_ChargeTypes_ChargeTypeId",
                table: "OrderCharges");

            migrationBuilder.AlterColumn<string>(
                name: "ChargeTypeId",
                table: "OrderCharges",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<decimal>(
                name: "DayAmount",
                table: "OrderCharges",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "ChargeTypeId",
                table: "ChargeOrders",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeOrders_ChargeTypes_ChargeTypeId",
                table: "ChargeOrders",
                column: "ChargeTypeId",
                principalTable: "ChargeTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderCharges_ChargeTypes_ChargeTypeId",
                table: "OrderCharges",
                column: "ChargeTypeId",
                principalTable: "ChargeTypes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargeOrders_ChargeTypes_ChargeTypeId",
                table: "ChargeOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderCharges_ChargeTypes_ChargeTypeId",
                table: "OrderCharges");

            migrationBuilder.DropColumn(
                name: "DayAmount",
                table: "OrderCharges");

            migrationBuilder.AlterColumn<string>(
                name: "ChargeTypeId",
                table: "OrderCharges",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ChargeTypeId",
                table: "ChargeOrders",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeOrders_ChargeTypes_ChargeTypeId",
                table: "ChargeOrders",
                column: "ChargeTypeId",
                principalTable: "ChargeTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderCharges_ChargeTypes_ChargeTypeId",
                table: "OrderCharges",
                column: "ChargeTypeId",
                principalTable: "ChargeTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
