using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class SlideImagesArray : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PackageSlideImages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemPackageId = table.Column<string>(type: "text", nullable: true),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageSlideImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackageSlideImages_ItemPackages_ItemPackageId",
                        column: x => x.ItemPackageId,
                        principalTable: "ItemPackages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ParentSlideImages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemParentId = table.Column<string>(type: "text", nullable: true),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentSlideImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParentSlideImages_ItemParents_ItemParentId",
                        column: x => x.ItemParentId,
                        principalTable: "ItemParents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SlideImages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SlideImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SlideImages_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PackageSlideImages_ItemPackageId",
                table: "PackageSlideImages",
                column: "ItemPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentSlideImages_ItemParentId",
                table: "ParentSlideImages",
                column: "ItemParentId");

            migrationBuilder.CreateIndex(
                name: "IX_SlideImages_ItemId",
                table: "SlideImages",
                column: "ItemId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PackageSlideImages");

            migrationBuilder.DropTable(
                name: "ParentSlideImages");

            migrationBuilder.DropTable(
                name: "SlideImages");
        }
    }
}
