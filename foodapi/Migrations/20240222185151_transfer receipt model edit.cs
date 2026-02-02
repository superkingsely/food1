using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class transferreceiptmodeledit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OriginLocationId",
                table: "StockTransferReceipt",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferReceipt_OriginLocationId",
                table: "StockTransferReceipt",
                column: "OriginLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransferReceipt_Locations_OriginLocationId",
                table: "StockTransferReceipt",
                column: "OriginLocationId",
                principalTable: "Locations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockTransferReceipt_Locations_OriginLocationId",
                table: "StockTransferReceipt");

            migrationBuilder.DropIndex(
                name: "IX_StockTransferReceipt_OriginLocationId",
                table: "StockTransferReceipt");

            migrationBuilder.DropColumn(
                name: "OriginLocationId",
                table: "StockTransferReceipt");
        }
    }
}
