using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class CustomChannelModelEdit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomChannels_RevenueCenters_RevenueCenterId",
                table: "CustomChannels");

            migrationBuilder.DropIndex(
                name: "IX_CustomChannels_RevenueCenterId",
                table: "CustomChannels");

            migrationBuilder.DropColumn(
                name: "Percentage",
                table: "CustomChannels");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "CustomChannels");

            migrationBuilder.CreateTable(
                name: "ChannelRevenueCenters",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: false),
                    CustomChannelId = table.Column<string>(type: "text", nullable: true),
                    Percentage = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChannelRevenueCenters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChannelRevenueCenters_CustomChannels_CustomChannelId",
                        column: x => x.CustomChannelId,
                        principalTable: "CustomChannels",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ChannelRevenueCenters_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChannelRevenueCenters_CustomChannelId",
                table: "ChannelRevenueCenters",
                column: "CustomChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_ChannelRevenueCenters_RevenueCenterId",
                table: "ChannelRevenueCenters",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChannelRevenueCenters");

            migrationBuilder.AddColumn<decimal>(
                name: "Percentage",
                table: "CustomChannels",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "CustomChannels",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomChannels_RevenueCenterId",
                table: "CustomChannels",
                column: "RevenueCenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomChannels_RevenueCenters_RevenueCenterId",
                table: "CustomChannels",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");
        }
    }
}
