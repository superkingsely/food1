using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class Customerloyalty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Loyalties_Customers_CustomerId",
                table: "Loyalties");

            migrationBuilder.DropIndex(
                name: "IX_Loyalties_CustomerId",
                table: "Loyalties");

            migrationBuilder.AddColumn<string>(
                name: "LoyaltyId",
                table: "Customers",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Loyalties_CustomerId",
                table: "Loyalties",
                column: "CustomerId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Loyalties_Customers_CustomerId",
                table: "Loyalties",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Loyalties_Customers_CustomerId",
                table: "Loyalties");

            migrationBuilder.DropIndex(
                name: "IX_Loyalties_CustomerId",
                table: "Loyalties");

            migrationBuilder.DropColumn(
                name: "LoyaltyId",
                table: "Customers");

            migrationBuilder.CreateIndex(
                name: "IX_Loyalties_CustomerId",
                table: "Loyalties",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Loyalties_Customers_CustomerId",
                table: "Loyalties",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");
        }
    }
}
