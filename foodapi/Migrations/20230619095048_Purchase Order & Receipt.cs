using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class PurchaseOrderReceipt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseReceipt_ItemPurchaseRequest_ItemPurchaseRequest~",
                table: "ItemPurchaseReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseReceipt_PurchaseReceipt_PurchaseReceiptId",
                table: "ItemPurchaseReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseRequest_ItemRequests_ItemRequestId",
                table: "ItemPurchaseRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseRequest_Locations_StoreLocationId",
                table: "ItemPurchaseRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseRequest_PurchaseOrder_PurchaseOrderId",
                table: "ItemPurchaseRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseRequest_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemPurchaseRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrder_Restaurants_RestaurantId",
                table: "PurchaseOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrder_StockRequests_StockRequestId",
                table: "PurchaseOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipt_AspNetUsers_ApprovedById",
                table: "PurchaseReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipt_AspNetUsers_ReceivedById",
                table: "PurchaseReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipt_PurchaseOrder_PurchaseOrderId",
                table: "PurchaseReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipt_Restaurants_RestaurantId",
                table: "PurchaseReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_StockLogs_PurchaseOrder_PurchaseOrderId",
                table: "StockLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_StockLogs_PurchaseReceipt_PurchaseReceiptId",
                table: "StockLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PurchaseReceipt",
                table: "PurchaseReceipt");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PurchaseOrder",
                table: "PurchaseOrder");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemPurchaseRequest",
                table: "ItemPurchaseRequest");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemPurchaseReceipt",
                table: "ItemPurchaseReceipt");

            migrationBuilder.RenameTable(
                name: "PurchaseReceipt",
                newName: "PurchaseReceipts");

            migrationBuilder.RenameTable(
                name: "PurchaseOrder",
                newName: "PurchaseOrders");

            migrationBuilder.RenameTable(
                name: "ItemPurchaseRequest",
                newName: "ItemPurchaseRequests");

            migrationBuilder.RenameTable(
                name: "ItemPurchaseReceipt",
                newName: "ItemPurchaseReceipts");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseReceipt_RestaurantId",
                table: "PurchaseReceipts",
                newName: "IX_PurchaseReceipts_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseReceipt_ReceivedById",
                table: "PurchaseReceipts",
                newName: "IX_PurchaseReceipts_ReceivedById");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseReceipt_PurchaseOrderId",
                table: "PurchaseReceipts",
                newName: "IX_PurchaseReceipts_PurchaseOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseReceipt_ApprovedById",
                table: "PurchaseReceipts",
                newName: "IX_PurchaseReceipts_ApprovedById");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseOrder_StockRequestId",
                table: "PurchaseOrders",
                newName: "IX_PurchaseOrders_StockRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseOrder_RestaurantId",
                table: "PurchaseOrders",
                newName: "IX_PurchaseOrders_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseRequest_UnitOfMeasurementId",
                table: "ItemPurchaseRequests",
                newName: "IX_ItemPurchaseRequests_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseRequest_StoreLocationId",
                table: "ItemPurchaseRequests",
                newName: "IX_ItemPurchaseRequests_StoreLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseRequest_PurchaseOrderId",
                table: "ItemPurchaseRequests",
                newName: "IX_ItemPurchaseRequests_PurchaseOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseRequest_ItemRequestId",
                table: "ItemPurchaseRequests",
                newName: "IX_ItemPurchaseRequests_ItemRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseReceipt_PurchaseReceiptId",
                table: "ItemPurchaseReceipts",
                newName: "IX_ItemPurchaseReceipts_PurchaseReceiptId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseReceipt_ItemPurchaseRequestId",
                table: "ItemPurchaseReceipts",
                newName: "IX_ItemPurchaseReceipts_ItemPurchaseRequestId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "PurchaseReceipts",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<decimal>(
                name: "Quantity",
                table: "ItemPurchaseReceipts",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PurchaseReceipts",
                table: "PurchaseReceipts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PurchaseOrders",
                table: "PurchaseOrders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemPurchaseRequests",
                table: "ItemPurchaseRequests",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemPurchaseReceipts",
                table: "ItemPurchaseReceipts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseReceipts_ItemPurchaseRequests_ItemPurchaseReque~",
                table: "ItemPurchaseReceipts",
                column: "ItemPurchaseRequestId",
                principalTable: "ItemPurchaseRequests",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseReceipts_PurchaseReceipts_PurchaseReceiptId",
                table: "ItemPurchaseReceipts",
                column: "PurchaseReceiptId",
                principalTable: "PurchaseReceipts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseRequests_ItemRequests_ItemRequestId",
                table: "ItemPurchaseRequests",
                column: "ItemRequestId",
                principalTable: "ItemRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseRequests_Locations_StoreLocationId",
                table: "ItemPurchaseRequests",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseRequests_PurchaseOrders_PurchaseOrderId",
                table: "ItemPurchaseRequests",
                column: "PurchaseOrderId",
                principalTable: "PurchaseOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseRequests_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemPurchaseRequests",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Restaurants_RestaurantId",
                table: "PurchaseOrders",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_StockRequests_StockRequestId",
                table: "PurchaseOrders",
                column: "StockRequestId",
                principalTable: "StockRequests",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipts_AspNetUsers_ApprovedById",
                table: "PurchaseReceipts",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipts_AspNetUsers_ReceivedById",
                table: "PurchaseReceipts",
                column: "ReceivedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipts_PurchaseOrders_PurchaseOrderId",
                table: "PurchaseReceipts",
                column: "PurchaseOrderId",
                principalTable: "PurchaseOrders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipts_Restaurants_RestaurantId",
                table: "PurchaseReceipts",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockLogs_PurchaseOrders_PurchaseOrderId",
                table: "StockLogs",
                column: "PurchaseOrderId",
                principalTable: "PurchaseOrders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockLogs_PurchaseReceipts_PurchaseReceiptId",
                table: "StockLogs",
                column: "PurchaseReceiptId",
                principalTable: "PurchaseReceipts",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseReceipts_ItemPurchaseRequests_ItemPurchaseReque~",
                table: "ItemPurchaseReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseReceipts_PurchaseReceipts_PurchaseReceiptId",
                table: "ItemPurchaseReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseRequests_ItemRequests_ItemRequestId",
                table: "ItemPurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseRequests_Locations_StoreLocationId",
                table: "ItemPurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseRequests_PurchaseOrders_PurchaseOrderId",
                table: "ItemPurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPurchaseRequests_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemPurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Restaurants_RestaurantId",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_StockRequests_StockRequestId",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipts_AspNetUsers_ApprovedById",
                table: "PurchaseReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipts_AspNetUsers_ReceivedById",
                table: "PurchaseReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipts_PurchaseOrders_PurchaseOrderId",
                table: "PurchaseReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReceipts_Restaurants_RestaurantId",
                table: "PurchaseReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_StockLogs_PurchaseOrders_PurchaseOrderId",
                table: "StockLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_StockLogs_PurchaseReceipts_PurchaseReceiptId",
                table: "StockLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PurchaseReceipts",
                table: "PurchaseReceipts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PurchaseOrders",
                table: "PurchaseOrders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemPurchaseRequests",
                table: "ItemPurchaseRequests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemPurchaseReceipts",
                table: "ItemPurchaseReceipts");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "ItemPurchaseReceipts");

            migrationBuilder.RenameTable(
                name: "PurchaseReceipts",
                newName: "PurchaseReceipt");

            migrationBuilder.RenameTable(
                name: "PurchaseOrders",
                newName: "PurchaseOrder");

            migrationBuilder.RenameTable(
                name: "ItemPurchaseRequests",
                newName: "ItemPurchaseRequest");

            migrationBuilder.RenameTable(
                name: "ItemPurchaseReceipts",
                newName: "ItemPurchaseReceipt");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseReceipts_RestaurantId",
                table: "PurchaseReceipt",
                newName: "IX_PurchaseReceipt_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseReceipts_ReceivedById",
                table: "PurchaseReceipt",
                newName: "IX_PurchaseReceipt_ReceivedById");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseReceipts_PurchaseOrderId",
                table: "PurchaseReceipt",
                newName: "IX_PurchaseReceipt_PurchaseOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseReceipts_ApprovedById",
                table: "PurchaseReceipt",
                newName: "IX_PurchaseReceipt_ApprovedById");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseOrders_StockRequestId",
                table: "PurchaseOrder",
                newName: "IX_PurchaseOrder_StockRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseOrders_RestaurantId",
                table: "PurchaseOrder",
                newName: "IX_PurchaseOrder_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseRequests_UnitOfMeasurementId",
                table: "ItemPurchaseRequest",
                newName: "IX_ItemPurchaseRequest_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseRequests_StoreLocationId",
                table: "ItemPurchaseRequest",
                newName: "IX_ItemPurchaseRequest_StoreLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseRequests_PurchaseOrderId",
                table: "ItemPurchaseRequest",
                newName: "IX_ItemPurchaseRequest_PurchaseOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseRequests_ItemRequestId",
                table: "ItemPurchaseRequest",
                newName: "IX_ItemPurchaseRequest_ItemRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseReceipts_PurchaseReceiptId",
                table: "ItemPurchaseReceipt",
                newName: "IX_ItemPurchaseReceipt_PurchaseReceiptId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPurchaseReceipts_ItemPurchaseRequestId",
                table: "ItemPurchaseReceipt",
                newName: "IX_ItemPurchaseReceipt_ItemPurchaseRequestId");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "PurchaseReceipt",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PurchaseReceipt",
                table: "PurchaseReceipt",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PurchaseOrder",
                table: "PurchaseOrder",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemPurchaseRequest",
                table: "ItemPurchaseRequest",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemPurchaseReceipt",
                table: "ItemPurchaseReceipt",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseReceipt_ItemPurchaseRequest_ItemPurchaseRequest~",
                table: "ItemPurchaseReceipt",
                column: "ItemPurchaseRequestId",
                principalTable: "ItemPurchaseRequest",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseReceipt_PurchaseReceipt_PurchaseReceiptId",
                table: "ItemPurchaseReceipt",
                column: "PurchaseReceiptId",
                principalTable: "PurchaseReceipt",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseRequest_ItemRequests_ItemRequestId",
                table: "ItemPurchaseRequest",
                column: "ItemRequestId",
                principalTable: "ItemRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseRequest_Locations_StoreLocationId",
                table: "ItemPurchaseRequest",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseRequest_PurchaseOrder_PurchaseOrderId",
                table: "ItemPurchaseRequest",
                column: "PurchaseOrderId",
                principalTable: "PurchaseOrder",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPurchaseRequest_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemPurchaseRequest",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrder_Restaurants_RestaurantId",
                table: "PurchaseOrder",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrder_StockRequests_StockRequestId",
                table: "PurchaseOrder",
                column: "StockRequestId",
                principalTable: "StockRequests",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipt_AspNetUsers_ApprovedById",
                table: "PurchaseReceipt",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipt_AspNetUsers_ReceivedById",
                table: "PurchaseReceipt",
                column: "ReceivedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipt_PurchaseOrder_PurchaseOrderId",
                table: "PurchaseReceipt",
                column: "PurchaseOrderId",
                principalTable: "PurchaseOrder",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReceipt_Restaurants_RestaurantId",
                table: "PurchaseReceipt",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockLogs_PurchaseOrder_PurchaseOrderId",
                table: "StockLogs",
                column: "PurchaseOrderId",
                principalTable: "PurchaseOrder",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockLogs_PurchaseReceipt_PurchaseReceiptId",
                table: "StockLogs",
                column: "PurchaseReceiptId",
                principalTable: "PurchaseReceipt",
                principalColumn: "Id");
        }
    }
}
