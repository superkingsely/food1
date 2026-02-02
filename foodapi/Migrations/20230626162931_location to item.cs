using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class locationtoitem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemPreparationAreaId",
                table: "Staff",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "Locations",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StoreLocationId",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Staff_ItemPreparationAreaId",
                table: "Staff",
                column: "ItemPreparationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_RevenueCenterId",
                table: "Locations",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_StoreLocationId",
                table: "Items",
                column: "StoreLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Locations_StoreLocationId",
                table: "Items",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_RevenueCenters_RevenueCenterId",
                table: "Locations",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Staff_ItemPreparationAreas_ItemPreparationAreaId",
                table: "Staff",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Locations_StoreLocationId",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_RevenueCenters_RevenueCenterId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Staff_ItemPreparationAreas_ItemPreparationAreaId",
                table: "Staff");

            migrationBuilder.DropIndex(
                name: "IX_Staff_ItemPreparationAreaId",
                table: "Staff");

            migrationBuilder.DropIndex(
                name: "IX_Locations_RevenueCenterId",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Items_StoreLocationId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ItemPreparationAreaId",
                table: "Staff");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "StoreLocationId",
                table: "Items");
        }
    }
}
