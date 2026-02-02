using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class scheduledreports : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScheduledReportCronManagers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    CronExpression = table.Column<string>(type: "text", nullable: true),
                    CronName = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduledReportCronManagers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScheduledReports",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Frequency = table.Column<int>(type: "integer", nullable: false),
                    FrequencyType = table.Column<int>(type: "integer", nullable: false),
                    SendTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SendDay = table.Column<int>(type: "integer", nullable: true),
                    SendEmpty = table.Column<bool>(type: "boolean", nullable: false),
                    ReportFileFormat = table.Column<int>(type: "integer", nullable: false),
                    EmailAddresses = table.Column<List<string>>(type: "text[]", nullable: true),
                    CronName = table.Column<string>(type: "text", nullable: false),
                    ReportType = table.Column<int>(type: "integer", nullable: false),
                    DaysBefore = table.Column<int>(type: "integer", nullable: false),
                    DaysAfter = table.Column<int>(type: "integer", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduledReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduledReports_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScheduledReports_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ScheduledReportCrons",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ScheduledReportCronManagerId = table.Column<string>(type: "text", nullable: false),
                    ScheduledReportId = table.Column<string>(type: "text", nullable: false),
                    LastExecution = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduledReportCrons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduledReportCrons_ScheduledReportCronManagers_ScheduledR~",
                        column: x => x.ScheduledReportCronManagerId,
                        principalTable: "ScheduledReportCronManagers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScheduledReportCrons_ScheduledReports_ScheduledReportId",
                        column: x => x.ScheduledReportId,
                        principalTable: "ScheduledReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScheduledReportCrons_ScheduledReportCronManagerId",
                table: "ScheduledReportCrons",
                column: "ScheduledReportCronManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduledReportCrons_ScheduledReportId",
                table: "ScheduledReportCrons",
                column: "ScheduledReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduledReports_CronName",
                table: "ScheduledReports",
                column: "CronName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScheduledReports_RestaurantId",
                table: "ScheduledReports",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduledReports_RevenueCenterId",
                table: "ScheduledReports",
                column: "RevenueCenterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScheduledReportCrons");

            migrationBuilder.DropTable(
                name: "ScheduledReportCronManagers");

            migrationBuilder.DropTable(
                name: "ScheduledReports");
        }
    }
}
