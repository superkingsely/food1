using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class modelsrefactor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsQuickService",
                table: "Restaurants",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KDSEnabled",
                table: "Restaurants",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isFineDining",
                table: "Restaurants",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GuestCount",
                table: "Orders",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RevenueCenterId",
                table: "ItemClasses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RestaurantId",
                table: "Admins",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ParentRecipes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    SellingPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    ItemRecipeId = table.Column<string>(type: "text", nullable: true),
                    Unit = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    ItemParentId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentRecipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParentRecipes_ItemParents_ItemParentId",
                        column: x => x.ItemParentId,
                        principalTable: "ItemParents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ParentRecipes_ItemRecipes_ItemRecipeId",
                        column: x => x.ItemRecipeId,
                        principalTable: "ItemRecipes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CreatedById",
                table: "Orders",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemClasses_RevenueCenterId",
                table: "ItemClasses",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentRecipes_ItemParentId",
                table: "ParentRecipes",
                column: "ItemParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentRecipes_ItemRecipeId",
                table: "ParentRecipes",
                column: "ItemRecipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemClasses_RevenueCenters_RevenueCenterId",
                table: "ItemClasses",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Staff_CreatedById",
                table: "Orders",
                column: "CreatedById",
                principalTable: "Staff",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemClasses_RevenueCenters_RevenueCenterId",
                table: "ItemClasses");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Staff_CreatedById",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "ParentRecipes");

            migrationBuilder.DropIndex(
                name: "IX_Orders_CreatedById",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_ItemClasses_RevenueCenterId",
                table: "ItemClasses");

            migrationBuilder.DropColumn(
                name: "IsQuickService",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "KDSEnabled",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "isFineDining",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "GuestCount",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "RevenueCenterId",
                table: "ItemClasses");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "Admins");
        }
    }
}
