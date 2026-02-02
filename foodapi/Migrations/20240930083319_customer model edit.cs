using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class customermodeledit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SourceId",
                table: "Customers",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_SourceId",
                table: "Customers",
                column: "SourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Sources_SourceId",
                table: "Customers",
                column: "SourceId",
                principalTable: "Sources",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Sources_SourceId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_SourceId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "SourceId",
                table: "Customers");
        }
    }
}
