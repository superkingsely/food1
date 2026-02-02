using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class transformationedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "QuantityTransformed",
                table: "Transformations",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasurementId",
                table: "Transformations",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WasteQuantity",
                table: "Transformations",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.CreateIndex(
                name: "IX_Transformations_UnitOfMeasurementId",
                table: "Transformations",
                column: "UnitOfMeasurementId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transformations_UnitOfMeasurements_UnitOfMeasurementId",
                table: "Transformations",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transformations_UnitOfMeasurements_UnitOfMeasurementId",
                table: "Transformations");

            migrationBuilder.DropIndex(
                name: "IX_Transformations_UnitOfMeasurementId",
                table: "Transformations");

            migrationBuilder.DropColumn(
                name: "QuantityTransformed",
                table: "Transformations");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasurementId",
                table: "Transformations");

            migrationBuilder.DropColumn(
                name: "WasteQuantity",
                table: "Transformations");
        }
    }
}
