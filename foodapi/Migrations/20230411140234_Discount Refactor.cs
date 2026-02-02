using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class DiscountRefactor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiscountCodeUsage");

            migrationBuilder.DropColumn(
                name: "CanExpire",
                table: "DiscountCodes");

            migrationBuilder.DropColumn(
                name: "HasUseCountLimit",
                table: "DiscountCodes");

            migrationBuilder.DropColumn(
                name: "UseCountLimit",
                table: "DiscountCodes");

            migrationBuilder.AddColumn<string>(
                name: "CodeId",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscountCode",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DiscountType",
                table: "DiscountCodes",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "DiscountCodes",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "DiscountCodeOrder",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    DiscountCodeId = table.Column<string>(type: "text", nullable: false),
                    OrderId = table.Column<string>(type: "text", nullable: false),
                    AmountPaid = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiscountCodeOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiscountCodeOrder_DiscountCodes_DiscountCodeId",
                        column: x => x.DiscountCodeId,
                        principalTable: "DiscountCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DiscountCodeOrder_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CodeId",
                table: "Orders",
                column: "CodeId");

            migrationBuilder.CreateIndex(
                name: "IX_DiscountCodes_RestaurantId",
                table: "DiscountCodes",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_DiscountCodeOrder_DiscountCodeId",
                table: "DiscountCodeOrder",
                column: "DiscountCodeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiscountCodeOrder_OrderId",
                table: "DiscountCodeOrder",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_DiscountCodes_Restaurants_RestaurantId",
                table: "DiscountCodes",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_DiscountCodes_CodeId",
                table: "Orders",
                column: "CodeId",
                principalTable: "DiscountCodes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiscountCodes_Restaurants_RestaurantId",
                table: "DiscountCodes");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_DiscountCodes_CodeId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "DiscountCodeOrder");

            migrationBuilder.DropIndex(
                name: "IX_Orders_CodeId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_DiscountCodes_RestaurantId",
                table: "DiscountCodes");

            migrationBuilder.DropColumn(
                name: "CodeId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DiscountCode",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "DiscountCodes");

            migrationBuilder.AlterColumn<int>(
                name: "DiscountType",
                table: "DiscountCodes",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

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

            migrationBuilder.CreateTable(
                name: "DiscountCodeUsage",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    CodeId = table.Column<string>(type: "text", nullable: true),
                    OrderId = table.Column<string>(type: "text", nullable: true),
                    AmountPaid = table.Column<decimal>(type: "numeric", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiscountCodeUsage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiscountCodeUsage_DiscountCodes_CodeId",
                        column: x => x.CodeId,
                        principalTable: "DiscountCodes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DiscountCodeUsage_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DiscountCodeUsage_CodeId",
                table: "DiscountCodeUsage",
                column: "CodeId");

            migrationBuilder.CreateIndex(
                name: "IX_DiscountCodeUsage_OrderId",
                table: "DiscountCodeUsage",
                column: "OrderId");
        }
    }
}
