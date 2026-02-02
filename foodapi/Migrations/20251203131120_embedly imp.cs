using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class embedlyimp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OrganizationId",
                table: "NombaAccounts",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmbedlyRevCenters",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    NombaAccountId = table.Column<string>(type: "text", nullable: true),
                    OrganizationMappingId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmbedlyRevCenters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmbedlyRevCenters_NombaAccounts_NombaAccountId",
                        column: x => x.NombaAccountId,
                        principalTable: "NombaAccounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmbedlyRevCenters_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmbedlyRevCenters_NombaAccountId",
                table: "EmbedlyRevCenters",
                column: "NombaAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_EmbedlyRevCenters_RevenueCenterId",
                table: "EmbedlyRevCenters",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmbedlyRevCenters");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "NombaAccounts");
        }
    }
}
