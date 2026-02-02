using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class FinalShiftedit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FinalShiftId",
                table: "ShiftReports",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FinalShifts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    StoreLocationId = table.Column<string>(type: "text", nullable: true),
                    StaffId = table.Column<string>(type: "text", nullable: true),
                    ApprovedById = table.Column<string>(type: "text", nullable: true),
                    RejectedById = table.Column<string>(type: "text", nullable: true),
                    ShiftStart = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ShiftEnd = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalShifts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalShifts_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FinalShifts_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FinalShifts_Staff_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "Staff",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FinalShifts_Staff_RejectedById",
                        column: x => x.RejectedById,
                        principalTable: "Staff",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FinalShifts_Staff_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staff",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShiftReports_FinalShiftId",
                table: "ShiftReports",
                column: "FinalShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalShifts_ApprovedById",
                table: "FinalShifts",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_FinalShifts_RejectedById",
                table: "FinalShifts",
                column: "RejectedById");

            migrationBuilder.CreateIndex(
                name: "IX_FinalShifts_RestaurantId",
                table: "FinalShifts",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalShifts_StaffId",
                table: "FinalShifts",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalShifts_StoreLocationId",
                table: "FinalShifts",
                column: "StoreLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftReports_FinalShifts_FinalShiftId",
                table: "ShiftReports",
                column: "FinalShiftId",
                principalTable: "FinalShifts",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftReports_FinalShifts_FinalShiftId",
                table: "ShiftReports");

            migrationBuilder.DropTable(
                name: "FinalShifts");

            migrationBuilder.DropIndex(
                name: "IX_ShiftReports_FinalShiftId",
                table: "ShiftReports");

            migrationBuilder.DropColumn(
                name: "FinalShiftId",
                table: "ShiftReports");
        }
    }
}
