using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class UOMRelationship : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UnitOfMeasurementRelationships",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UnitOneId = table.Column<string>(type: "text", nullable: true),
                    UnitTwoId = table.Column<string>(type: "text", nullable: true),
                    Relationship = table.Column<string>(type: "text", nullable: true),
                    Value = table.Column<double>(type: "double precision", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitOfMeasurementRelationships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnitOfMeasurementRelationships_UnitOfMeasurements_UnitOneId",
                        column: x => x.UnitOneId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UnitOfMeasurementRelationships_UnitOfMeasurements_UnitTwoId",
                        column: x => x.UnitTwoId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasurementRelationships_UnitOneId",
                table: "UnitOfMeasurementRelationships",
                column: "UnitOneId");

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasurementRelationships_UnitTwoId",
                table: "UnitOfMeasurementRelationships",
                column: "UnitTwoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UnitOfMeasurementRelationships");
        }
    }
}
