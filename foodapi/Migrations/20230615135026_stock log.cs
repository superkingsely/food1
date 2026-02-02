using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class stocklog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItemStoreLocation",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: false),
                    StoreLocationId = table.Column<string>(type: "text", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: false),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: false),
                    AvailableQuantity = table.Column<double>(type: "double precision", nullable: false),
                    ThresholdQuantity = table.Column<double>(type: "double precision", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemStoreLocation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemStoreLocation_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemStoreLocation_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemStoreLocation_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemStoreLocation_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrder",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    StockRequestId = table.Column<string>(type: "text", nullable: true),
                    PurchaseAgreement = table.Column<string>(type: "text", nullable: true),
                    ConfirmationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DateCompleted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EffectiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Currency = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Total = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrder_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseOrder_StockRequests_StockRequestId",
                        column: x => x.StockRequestId,
                        principalTable: "StockRequests",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StockTake",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: true),
                    StoreLocationId = table.Column<string>(type: "text", nullable: false),
                    ExpenseAccount = table.Column<string>(type: "text", nullable: true),
                    Reference = table.Column<string>(type: "text", nullable: true),
                    EffectiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DateAccepted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    InclQuantityOnHand = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockTake", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockTake_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockTake_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockTake_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockTransfer",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: false),
                    StockRequestId = table.Column<string>(type: "text", nullable: true),
                    OriginatingTransferRequestId = table.Column<string>(type: "text", nullable: false),
                    DestinationTransferRequestId = table.Column<string>(type: "text", nullable: true),
                    RequestDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ScheduledDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateCompleted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsAccepted = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockTransfer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockTransfer_Locations_DestinationTransferRequestId",
                        column: x => x.DestinationTransferRequestId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockTransfer_Locations_OriginatingTransferRequestId",
                        column: x => x.OriginatingTransferRequestId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockTransfer_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockTransfer_StockRequests_StockRequestId",
                        column: x => x.StockRequestId,
                        principalTable: "StockRequests",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemPurchaseRequest",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    PurchaseOrderId = table.Column<string>(type: "text", nullable: false),
                    ItemRequestId = table.Column<string>(type: "text", nullable: false),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: true),
                    StoreLocationId = table.Column<string>(type: "text", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    Tax = table.Column<decimal>(type: "numeric", nullable: false),
                    SubTotal = table.Column<decimal>(type: "numeric", nullable: false),
                    Total = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemPurchaseRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemPurchaseRequest_ItemRequests_ItemRequestId",
                        column: x => x.ItemRequestId,
                        principalTable: "ItemRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemPurchaseRequest_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemPurchaseRequest_PurchaseOrder_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemPurchaseRequest_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PurchaseReceipt",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    ReceivedById = table.Column<string>(type: "text", nullable: true),
                    PurchaseOrderId = table.Column<string>(type: "text", nullable: true),
                    InvoiceDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Reference = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ApprovedById = table.Column<string>(type: "text", nullable: true),
                    ItemsReceived = table.Column<bool>(type: "boolean", nullable: false),
                    TaxInclusive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCompleted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DateRejected = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Total = table.Column<decimal>(type: "numeric", nullable: false),
                    VendorReceipt = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseReceipt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseReceipt_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseReceipt_AspNetUsers_ReceivedById",
                        column: x => x.ReceivedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseReceipt_PurchaseOrder_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrder",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseReceipt_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemStockTake",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemStoreId = table.Column<string>(type: "text", nullable: false),
                    StockTakeId = table.Column<string>(type: "text", nullable: false),
                    SerialNo = table.Column<string>(type: "text", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: false),
                    QuantityOnHand = table.Column<double>(type: "double precision", nullable: false),
                    StockTakeQuantity = table.Column<double>(type: "double precision", nullable: false),
                    Variance = table.Column<double>(type: "double precision", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemStockTake", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemStockTake_ItemStoreLocation_ItemStoreId",
                        column: x => x.ItemStoreId,
                        principalTable: "ItemStoreLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemStockTake_StockTake_StockTakeId",
                        column: x => x.StockTakeId,
                        principalTable: "StockTake",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemStockTake_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemStockTransfer",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemId = table.Column<string>(type: "text", nullable: false),
                    UnitOfMeasurementId = table.Column<string>(type: "text", nullable: false),
                    QuantityUOM = table.Column<double>(type: "double precision", nullable: false),
                    QuantityNeeded = table.Column<int>(type: "integer", nullable: false),
                    QuantityAvailable = table.Column<int>(type: "integer", nullable: false),
                    StockTransferId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemStockTransfer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemStockTransfer_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemStockTransfer_StockTransfer_StockTransferId",
                        column: x => x.StockTransferId,
                        principalTable: "StockTransfer",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemStockTransfer_UnitOfMeasurements_UnitOfMeasurementId",
                        column: x => x.UnitOfMeasurementId,
                        principalTable: "UnitOfMeasurements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockTransferReceipt",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: false),
                    StoreLocationId = table.Column<string>(type: "text", nullable: false),
                    ReceivedById = table.Column<string>(type: "text", nullable: false),
                    StockTransferId = table.Column<string>(type: "text", nullable: false),
                    Reference = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ApprovedById = table.Column<string>(type: "text", nullable: true),
                    ItemsReceived = table.Column<bool>(type: "boolean", nullable: false),
                    DateCompleted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DateRejected = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockTransferReceipt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockTransferReceipt_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockTransferReceipt_AspNetUsers_ReceivedById",
                        column: x => x.ReceivedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockTransferReceipt_Locations_StoreLocationId",
                        column: x => x.StoreLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockTransferReceipt_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockTransferReceipt_StockTransfer_StockTransferId",
                        column: x => x.StockTransferId,
                        principalTable: "StockTransfer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemPurchaseReceipt",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemPurchaseRequestId = table.Column<string>(type: "text", nullable: true),
                    ReceivedQuantity = table.Column<int>(type: "integer", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    Tax = table.Column<decimal>(type: "numeric", nullable: false),
                    SubTotal = table.Column<decimal>(type: "numeric", nullable: false),
                    Total = table.Column<decimal>(type: "numeric", nullable: false),
                    PurchaseReceiptId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemPurchaseReceipt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemPurchaseReceipt_ItemPurchaseRequest_ItemPurchaseRequest~",
                        column: x => x.ItemPurchaseRequestId,
                        principalTable: "ItemPurchaseRequest",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemPurchaseReceipt_PurchaseReceipt_PurchaseReceiptId",
                        column: x => x.PurchaseReceiptId,
                        principalTable: "PurchaseReceipt",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemStockTransferReceipt",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ItemStockTransferId = table.Column<string>(type: "text", nullable: true),
                    ReceivedQuantity = table.Column<int>(type: "integer", nullable: false),
                    StockTransferReceiptId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemStockTransferReceipt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemStockTransferReceipt_ItemStockTransfer_ItemStockTransfe~",
                        column: x => x.ItemStockTransferId,
                        principalTable: "ItemStockTransfer",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemStockTransferReceipt_StockTransferReceipt_StockTransfer~",
                        column: x => x.StockTransferReceiptId,
                        principalTable: "StockTransferReceipt",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StockLogs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    Activity = table.Column<string>(type: "text", nullable: false),
                    RestaurantId = table.Column<string>(type: "text", nullable: true),
                    StockRequestId = table.Column<string>(type: "text", nullable: true),
                    PurchaseOrderId = table.Column<string>(type: "text", nullable: true),
                    PurchaseReceiptId = table.Column<string>(type: "text", nullable: true),
                    StockTransferId = table.Column<string>(type: "text", nullable: true),
                    StockTransferReceiptId = table.Column<string>(type: "text", nullable: true),
                    StockTakeId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockLogs_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockLogs_PurchaseOrder_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrder",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockLogs_PurchaseReceipt_PurchaseReceiptId",
                        column: x => x.PurchaseReceiptId,
                        principalTable: "PurchaseReceipt",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockLogs_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockLogs_StockRequests_StockRequestId",
                        column: x => x.StockRequestId,
                        principalTable: "StockRequests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockLogs_StockTake_StockTakeId",
                        column: x => x.StockTakeId,
                        principalTable: "StockTake",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockLogs_StockTransfer_StockTransferId",
                        column: x => x.StockTransferId,
                        principalTable: "StockTransfer",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockLogs_StockTransferReceipt_StockTransferReceiptId",
                        column: x => x.StockTransferReceiptId,
                        principalTable: "StockTransferReceipt",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemPurchaseReceipt_ItemPurchaseRequestId",
                table: "ItemPurchaseReceipt",
                column: "ItemPurchaseRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPurchaseReceipt_PurchaseReceiptId",
                table: "ItemPurchaseReceipt",
                column: "PurchaseReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPurchaseRequest_ItemRequestId",
                table: "ItemPurchaseRequest",
                column: "ItemRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPurchaseRequest_PurchaseOrderId",
                table: "ItemPurchaseRequest",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPurchaseRequest_StoreLocationId",
                table: "ItemPurchaseRequest",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPurchaseRequest_UnitOfMeasurementId",
                table: "ItemPurchaseRequest",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTake_ItemStoreId",
                table: "ItemStockTake",
                column: "ItemStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTake_StockTakeId",
                table: "ItemStockTake",
                column: "StockTakeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTake_UnitOfMeasurementId",
                table: "ItemStockTake",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTransfer_ItemId",
                table: "ItemStockTransfer",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTransfer_StockTransferId",
                table: "ItemStockTransfer",
                column: "StockTransferId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTransfer_UnitOfMeasurementId",
                table: "ItemStockTransfer",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTransferReceipt_ItemStockTransferId",
                table: "ItemStockTransferReceipt",
                column: "ItemStockTransferId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockTransferReceipt_StockTransferReceiptId",
                table: "ItemStockTransferReceipt",
                column: "StockTransferReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStoreLocation_ItemId",
                table: "ItemStoreLocation",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStoreLocation_RestaurantId",
                table: "ItemStoreLocation",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStoreLocation_StoreLocationId",
                table: "ItemStoreLocation",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStoreLocation_UnitOfMeasurementId",
                table: "ItemStoreLocation",
                column: "UnitOfMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_RestaurantId",
                table: "PurchaseOrder",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_StockRequestId",
                table: "PurchaseOrder",
                column: "StockRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipt_ApprovedById",
                table: "PurchaseReceipt",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipt_PurchaseOrderId",
                table: "PurchaseReceipt",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipt_ReceivedById",
                table: "PurchaseReceipt",
                column: "ReceivedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipt_RestaurantId",
                table: "PurchaseReceipt",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_StockLogs_PurchaseOrderId",
                table: "StockLogs",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockLogs_PurchaseReceiptId",
                table: "StockLogs",
                column: "PurchaseReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_StockLogs_RestaurantId",
                table: "StockLogs",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_StockLogs_StockRequestId",
                table: "StockLogs",
                column: "StockRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_StockLogs_StockTakeId",
                table: "StockLogs",
                column: "StockTakeId");

            migrationBuilder.CreateIndex(
                name: "IX_StockLogs_StockTransferId",
                table: "StockLogs",
                column: "StockTransferId");

            migrationBuilder.CreateIndex(
                name: "IX_StockLogs_StockTransferReceiptId",
                table: "StockLogs",
                column: "StockTransferReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_StockLogs_UserId",
                table: "StockLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTake_RestaurantId",
                table: "StockTake",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTake_StoreLocationId",
                table: "StockTake",
                column: "StoreLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTake_UserId",
                table: "StockTake",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransfer_DestinationTransferRequestId",
                table: "StockTransfer",
                column: "DestinationTransferRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransfer_OriginatingTransferRequestId",
                table: "StockTransfer",
                column: "OriginatingTransferRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransfer_RestaurantId",
                table: "StockTransfer",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransfer_StockRequestId",
                table: "StockTransfer",
                column: "StockRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferReceipt_ApprovedById",
                table: "StockTransferReceipt",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferReceipt_ReceivedById",
                table: "StockTransferReceipt",
                column: "ReceivedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferReceipt_RestaurantId",
                table: "StockTransferReceipt",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferReceipt_StockTransferId",
                table: "StockTransferReceipt",
                column: "StockTransferId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferReceipt_StoreLocationId",
                table: "StockTransferReceipt",
                column: "StoreLocationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemPurchaseReceipt");

            migrationBuilder.DropTable(
                name: "ItemStockTake");

            migrationBuilder.DropTable(
                name: "ItemStockTransferReceipt");

            migrationBuilder.DropTable(
                name: "StockLogs");

            migrationBuilder.DropTable(
                name: "ItemPurchaseRequest");

            migrationBuilder.DropTable(
                name: "ItemStoreLocation");

            migrationBuilder.DropTable(
                name: "ItemStockTransfer");

            migrationBuilder.DropTable(
                name: "PurchaseReceipt");

            migrationBuilder.DropTable(
                name: "StockTake");

            migrationBuilder.DropTable(
                name: "StockTransferReceipt");

            migrationBuilder.DropTable(
                name: "PurchaseOrder");

            migrationBuilder.DropTable(
                name: "StockTransfer");
        }
    }
}
