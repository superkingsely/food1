using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class ItemPackageParents : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tax",
                table: "Orders");

            migrationBuilder.AddColumn<string>(
                name: "TaxId",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ItemType",
                table: "Items",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasurementId",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VendorId",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemPackageId",
                table: "ItemOrders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemParentId",
                table: "ItemOrders",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Taxes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taxes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UnitOfMeasurements",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    UnitCode = table.Column<string>(type: "text", nullable: true),
                    Category = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitOfMeasurements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vendors",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    Website = table.Column<string>(type: "text", nullable: true),
                    Currency = table.Column<string>(type: "text", nullable: true),
                    Address = table.Column<string>(type: "text", nullable: true),
                    City = table.Column<string>(type: "text", nullable: true),
                    State = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vendors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vendors_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemPackages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: true),
                    ItemType = table.Column<string>(type: "text", nullable: true),
                    ItemGroup = table.Column<string>(type: "text", nullable: true),
                    ItemClassId = table.Column<string>(type: "text", nullable: true),
                    ItemPreparationAreaId = table.Column<string>(type: "text", nullable: true),
                    Unit = table.Column<int>(type: "integer", nullable: false),
                    CostPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    ImageAltText = table.Column<string>(type: "text", nullable: true),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: true),
                    VendorId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemPackages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemPackages_ItemClasses_ItemClassId",
                        column: x => x.ItemClassId,
                        principalTable: "ItemClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemPackages_ItemPreparationAreas_ItemPreparationAreaId",
                        column: x => x.ItemPreparationAreaId,
                        principalTable: "ItemPreparationAreas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemPackages_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemPackages_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemPackages_Vendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "Vendors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemParents",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RevenueCenterId = table.Column<string>(type: "text", nullable: true),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: true),
                    VendorId = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Unit = table.Column<int>(type: "integer", nullable: false),
                    ItemType = table.Column<string>(type: "text", nullable: true),
                    ItemGroup = table.Column<string>(type: "text", nullable: true),
                    ItemClassId = table.Column<string>(type: "text", nullable: true),
                    ItemPreparationAreaId = table.Column<string>(type: "text", nullable: true),
                    CostPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    ImageAltText = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemParents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemParents_ItemClasses_ItemClassId",
                        column: x => x.ItemClassId,
                        principalTable: "ItemClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemParents_ItemPreparationAreas_ItemPreparationAreaId",
                        column: x => x.ItemPreparationAreaId,
                        principalTable: "ItemPreparationAreas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemParents_RevenueCenters_RevenueCenterId",
                        column: x => x.RevenueCenterId,
                        principalTable: "RevenueCenters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemParents_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemParents_Vendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "Vendors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PackageItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    CostPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    ItemPackageId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackageItems_ItemPackages_ItemPackageId",
                        column: x => x.ItemPackageId,
                        principalTable: "ItemPackages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PackageItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemParentBodies",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: true),
                    ItemParentId = table.Column<string>(type: "text", nullable: true),
                    CostPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemParentBodies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemParentBodies_ItemParents_ItemParentId",
                        column: x => x.ItemParentId,
                        principalTable: "ItemParents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemParentBodies_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PackageParentItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    CostPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    ItemParentId = table.Column<string>(type: "text", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    ItemPackageId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageParentItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackageParentItems_ItemPackages_ItemPackageId",
                        column: x => x.ItemPackageId,
                        principalTable: "ItemPackages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PackageParentItems_ItemParents_ItemParentId",
                        column: x => x.ItemParentId,
                        principalTable: "ItemParents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_TaxId",
                table: "Orders",
                column: "TaxId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_UnitOfMeasurementId",
                table: "Items",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_VendorId",
                table: "Items",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOrders_ItemPackageId",
                table: "ItemOrders",
                column: "ItemPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOrders_ItemParentId",
                table: "ItemOrders",
                column: "ItemParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_ItemClassId",
                table: "ItemPackages",
                column: "ItemClassId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_ItemPreparationAreaId",
                table: "ItemPackages",
                column: "ItemPreparationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_RevenueCenterId",
                table: "ItemPackages",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_UnitOfMeasurementId",
                table: "ItemPackages",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_VendorId",
                table: "ItemPackages",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParentBodies_ItemId",
                table: "ItemParentBodies",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParentBodies_ItemParentId",
                table: "ItemParentBodies",
                column: "ItemParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParents_ItemClassId",
                table: "ItemParents",
                column: "ItemClassId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParents_ItemPreparationAreaId",
                table: "ItemParents",
                column: "ItemPreparationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParents_RevenueCenterId",
                table: "ItemParents",
                column: "RevenueCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParents_UnitOfMeasurementId",
                table: "ItemParents",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemParents_VendorId",
                table: "ItemParents",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageItems_ItemId",
                table: "PackageItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageItems_ItemPackageId",
                table: "PackageItems",
                column: "ItemPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageParentItems_ItemPackageId",
                table: "PackageParentItems",
                column: "ItemPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageParentItems_ItemParentId",
                table: "PackageParentItems",
                column: "ItemParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Vendors_RestaurantId",
                table: "Vendors",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_ItemPackages_ItemPackageId",
                table: "ItemOrders",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemOrders_ItemParents_ItemParentId",
                table: "ItemOrders",
                column: "ItemParentId",
                principalTable: "ItemParents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_UnitOfMeasurements_UnitOfMeasurementId",
                table: "Items",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Vendors_VendorId",
                table: "Items",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Taxes_TaxId",
                table: "Orders",
                column: "TaxId",
                principalTable: "Taxes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_ItemPackages_ItemPackageId",
                table: "ItemOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemOrders_ItemParents_ItemParentId",
                table: "ItemOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_UnitOfMeasurements_UnitOfMeasurementId",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_Vendors_VendorId",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Taxes_TaxId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "ItemParentBodies");

            migrationBuilder.DropTable(
                name: "PackageItems");

            migrationBuilder.DropTable(
                name: "PackageParentItems");

            migrationBuilder.DropTable(
                name: "Taxes");

            migrationBuilder.DropTable(
                name: "ItemPackages");

            migrationBuilder.DropTable(
                name: "ItemParents");

            migrationBuilder.DropTable(
                name: "UnitOfMeasurements");

            migrationBuilder.DropTable(
                name: "Vendors");

            migrationBuilder.DropIndex(
                name: "IX_Orders_TaxId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Items_UnitOfMeasurementId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_VendorId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_ItemOrders_ItemPackageId",
                table: "ItemOrders");

            migrationBuilder.DropIndex(
                name: "IX_ItemOrders_ItemParentId",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "TaxId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasurementId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "VendorId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "ItemOrders");

            migrationBuilder.DropColumn(
                name: "ItemParentId",
                table: "ItemOrders");

            migrationBuilder.AddColumn<decimal>(
                name: "Tax",
                table: "Orders",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "ItemType",
                table: "Items",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}
