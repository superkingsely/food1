using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class poapprovedby : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovedById",
                table: "PurchaseOrders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectedById",
                table: "PurchaseOrders",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_ApprovedById",
                table: "PurchaseOrders",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_RejectedById",
                table: "PurchaseOrders",
                column: "RejectedById");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Staff_ApprovedById",
                table: "PurchaseOrders",
                column: "ApprovedById",
                principalTable: "Staff",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Staff_RejectedById",
                table: "PurchaseOrders",
                column: "RejectedById",
                principalTable: "Staff",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Staff_ApprovedById",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Staff_RejectedById",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_ApprovedById",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_RejectedById",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "RejectedById",
                table: "PurchaseOrders");
        }
    }
}
