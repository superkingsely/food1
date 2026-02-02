using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class rmvrelationshipfromitemPR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseRequests_UnitOfMeasurementRelationships_UnitOfM~",
                table: "ItemPurchaseRequests");

            migrationBuilder.DropIndex(
                name: "IX_ItemPurchaseRequests_UnitOfMeasurementRelationshipId",
                table: "ItemPurchaseRequests");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasurementRelationshipId",
                table: "ItemPurchaseRequests");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasurementRelationshipId",
                table: "ItemPurchaseRequests",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemPurchaseRequests_UnitOfMeasurementRelationshipId",
                table: "ItemPurchaseRequests",
                column: "UnitOfMeasurementRelationshipId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseRequests_UnitOfMeasurementRelationships_UnitOfM~",
                table: "ItemPurchaseRequests",
                column: "UnitOfMeasurementRelationshipId",
                principalTable: "UnitOfMeasurementRelationships",
                principalColumn: "Id");
        }
    }
}
