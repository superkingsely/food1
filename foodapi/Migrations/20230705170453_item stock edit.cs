using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class itemstockedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasurementRelationshipId",
                table: "ItemStoreLocations",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemStoreLocations_UnitOfMeasurementRelationshipId",
                table: "ItemStoreLocations",
                column: "UnitOfMeasurementRelationshipId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStoreLocations_UnitOfMeasurementRelationships_UnitOfMea~",
                table: "ItemStoreLocations",
                column: "UnitOfMeasurementRelationshipId",
                principalTable: "UnitOfMeasurementRelationships",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStoreLocations_UnitOfMeasurementRelationships_UnitOfMea~",
                table: "ItemStoreLocations");

            migrationBuilder.DropIndex(
                name: "IX_ItemStoreLocations_UnitOfMeasurementRelationshipId",
                table: "ItemStoreLocations");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasurementRelationshipId",
                table: "ItemStoreLocations");
        }
    }
}
