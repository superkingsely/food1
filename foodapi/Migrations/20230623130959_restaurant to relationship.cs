using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class restauranttorelationship : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "UnitOfMeasurementRelationships",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasurementRelationships_RestaurantId",
                table: "UnitOfMeasurementRelationships",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_UnitOfMeasurementRelationships_Restaurants_RestaurantId",
                table: "UnitOfMeasurementRelationships",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UnitOfMeasurementRelationships_Restaurants_RestaurantId",
                table: "UnitOfMeasurementRelationships");

            migrationBuilder.DropIndex(
                name: "IX_UnitOfMeasurementRelationships_RestaurantId",
                table: "UnitOfMeasurementRelationships");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "UnitOfMeasurementRelationships");
        }
    }
}
