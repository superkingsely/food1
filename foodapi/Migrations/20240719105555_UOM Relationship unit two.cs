using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class UOMRelationshipunittwo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UnitTwoId",
                table: "UnitOfMeasurementRelationships",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasurementRelationships_UnitTwoId",
                table: "UnitOfMeasurementRelationships",
                column: "UnitTwoId");

            migrationBuilder.AddForeignKey(
                name: "FK_UnitOfMeasurementRelationships_UnitOfMeasurements_UnitTwoId",
                table: "UnitOfMeasurementRelationships",
                column: "UnitTwoId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UnitOfMeasurementRelationships_UnitOfMeasurements_UnitTwoId",
                table: "UnitOfMeasurementRelationships");

            migrationBuilder.DropIndex(
                name: "IX_UnitOfMeasurementRelationships_UnitTwoId",
                table: "UnitOfMeasurementRelationships");

            migrationBuilder.DropColumn(
                name: "UnitTwoId",
                table: "UnitOfMeasurementRelationships");
        }
    }
}
