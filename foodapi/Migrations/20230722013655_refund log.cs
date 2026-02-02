using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class refundlog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasBeenRefunded",
                table: "Orders",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRefundOrder",
                table: "Orders",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SourceId",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrimary",
                table: "Locations",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "RefundLogs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: false),
                    OrderId = table.Column<string>(type: "text", nullable: true),
                    NewOrderId = table.Column<string>(type: "text", nullable: true),
                    SupplimentaryOrderId = table.Column<string>(type: "text", nullable: true),
                    RefundedByUserId = table.Column<string>(type: "text", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefundLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefundLogs_AspNetUsers_RefundedByUserId",
                        column: x => x.RefundedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RefundLogs_Orders_NewOrderId",
                        column: x => x.NewOrderId,
                        principalTable: "Orders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RefundLogs_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RefundLogs_Orders_SupplimentaryOrderId",
                        column: x => x.SupplimentaryOrderId,
                        principalTable: "Orders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RefundLogs_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_SourceId",
                table: "Orders",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_RefundLogs_NewOrderId",
                table: "RefundLogs",
                column: "NewOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_RefundLogs_OrderId",
                table: "RefundLogs",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_RefundLogs_RefundedByUserId",
                table: "RefundLogs",
                column: "RefundedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RefundLogs_RestaurantId",
                table: "RefundLogs",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_RefundLogs_SupplimentaryOrderId",
                table: "RefundLogs",
                column: "SupplimentaryOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Sources_SourceId",
                table: "Orders",
                column: "SourceId",
                principalTable: "Sources",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Sources_SourceId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "RefundLogs");

            migrationBuilder.DropIndex(
                name: "IX_Orders_SourceId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "HasBeenRefunded",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "IsRefundOrder",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "SourceId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "IsPrimary",
                table: "Locations");
        }
    }
}
