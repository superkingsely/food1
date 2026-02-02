using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class deductionlog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "OpeningQuantity",
                table: "DeductionLogs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "QuantityAdded",
                table: "DeductionLogs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "DeductionLogs",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StoreLocationId",
                table: "DeductionLogs",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasurementId",
                table: "DeductionLogs",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeductionLogs_StoreLocationId",
                table: "DeductionLogs",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_DeductionLogs_UnitOfMeasurementId",
                table: "DeductionLogs",
                column: "UnitOfMeasurementId");

            migrationBuilder.AddForeignKey(
                name: "FK_DeductionLogs_Locations_StoreLocationId",
                table: "DeductionLogs",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DeductionLogs_UnitOfMeasurements_UnitOfMeasurementId",
                table: "DeductionLogs",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DeductionLogs_Locations_StoreLocationId",
                table: "DeductionLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_DeductionLogs_UnitOfMeasurements_UnitOfMeasurementId",
                table: "DeductionLogs");

            migrationBuilder.DropIndex(
                name: "IX_DeductionLogs_StoreLocationId",
                table: "DeductionLogs");

            migrationBuilder.DropIndex(
                name: "IX_DeductionLogs_UnitOfMeasurementId",
                table: "DeductionLogs");

            migrationBuilder.DropColumn(
                name: "OpeningQuantity",
                table: "DeductionLogs");

            migrationBuilder.DropColumn(
                name: "QuantityAdded",
                table: "DeductionLogs");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "DeductionLogs");

            migrationBuilder.DropColumn(
                name: "StoreLocationId",
                table: "DeductionLogs");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasurementId",
                table: "DeductionLogs");
        }
    }
}
