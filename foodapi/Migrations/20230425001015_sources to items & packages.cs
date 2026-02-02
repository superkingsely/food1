using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class sourcestoitemspackages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Taxes_TaxId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_TaxId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "TaxId",
                table: "Orders");

            migrationBuilder.CreateTable(
                name: "OrderTax",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    TaxId = table.Column<string>(type: "text", nullable: true),
                    OrderId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderTax", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderTax_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OrderTax_Taxes_TaxId",
                        column: x => x.TaxId,
                        principalTable: "Taxes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Source",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Source", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItemPackageSource",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    SourceId = table.Column<string>(type: "text", nullable: false),
                    ItemPackageId = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemPackageSource", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemPackageSource_ItemPackages_ItemPackageId",
                        column: x => x.ItemPackageId,
                        principalTable: "ItemPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemPackageSource_Source_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Source",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemSource",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    SourceId = table.Column<string>(type: "text", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemSource", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemSource_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemSource_Source_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Source",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackageSource_ItemPackageId",
                table: "ItemPackageSource",
                column: "ItemPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackageSource_SourceId",
                table: "ItemPackageSource",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSource_ItemId",
                table: "ItemSource",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSource_SourceId",
                table: "ItemSource",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderTax_OrderId",
                table: "OrderTax",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderTax_TaxId",
                table: "OrderTax",
                column: "TaxId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemPackageSource");

            migrationBuilder.DropTable(
                name: "ItemSource");

            migrationBuilder.DropTable(
                name: "OrderTax");

            migrationBuilder.DropTable(
                name: "Source");

            migrationBuilder.AddColumn<string>(
                name: "TaxId",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_TaxId",
                table: "Orders",
                column: "TaxId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Taxes_TaxId",
                table: "Orders",
                column: "TaxId",
                principalTable: "Taxes",
                principalColumn: "Id");
        }
    }
}
