using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class offlineorders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOffline",
                table: "Orders",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaidAt",
                table: "Orders",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "PaymentById",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VoidedById",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedById",
                table: "ItemOrders",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PaymentById",
                table: "Orders",
                column: "PaymentById");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_VoidedById",
                table: "Orders",
                column: "VoidedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOrders_DeletedById",
                table: "ItemOrders",
                column: "DeletedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_Staff_DeletedById",
                table: "ItemOrders",
                column: "DeletedById",
                principalTable: "Staff",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Staff_PaymentById",
                table: "Orders",
                column: "PaymentById",
                principalTable: "Staff",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Staff_VoidedById",
                table: "Orders",
                column: "VoidedById",
                principalTable: "Staff",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_Staff_DeletedById",
                table: "ItemOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Staff_PaymentById",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Staff_VoidedById",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_PaymentById",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_VoidedById",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_ItemOrders_DeletedById",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "IsOffline",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaidAt",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentById",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "VoidedById",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DeletedById",
                table: "ItemOrders");
        }
    }
}
