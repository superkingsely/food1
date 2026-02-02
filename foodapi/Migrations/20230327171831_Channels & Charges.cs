using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    /// <inheritdoc />
    public partial class ChannelsCharges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargeOrder_ChargeTypes_ChargeTypeId",
                table: "ChargeOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeOrder_OrderCharges_OrderChargeId",
                table: "ChargeOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeOrder_Orders_OrderId",
                table: "ChargeOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentChannel_OrderPaymentChannels_OrderPaymentChannelId",
                table: "PaymentChannel");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentChannel_Orders_OrderId",
                table: "PaymentChannel");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentChannel_Restaurants_RestaurantId",
                table: "PaymentChannel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PaymentChannel",
                table: "PaymentChannel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ChargeOrder",
                table: "ChargeOrder");

            migrationBuilder.RenameTable(
                name: "PaymentChannel",
                newName: "PaymentChannels");

            migrationBuilder.RenameTable(
                name: "ChargeOrder",
                newName: "ChargeOrders");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentChannel_RestaurantId",
                table: "PaymentChannels",
                newName: "IX_PaymentChannels_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentChannel_OrderPaymentChannelId",
                table: "PaymentChannels",
                newName: "IX_PaymentChannels_OrderPaymentChannelId");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentChannel_OrderId",
                table: "PaymentChannels",
                newName: "IX_PaymentChannels_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ChargeOrder_OrderId",
                table: "ChargeOrders",
                newName: "IX_ChargeOrders_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ChargeOrder_OrderChargeId",
                table: "ChargeOrders",
                newName: "IX_ChargeOrders_OrderChargeId");

            migrationBuilder.RenameIndex(
                name: "IX_ChargeOrder_ChargeTypeId",
                table: "ChargeOrders",
                newName: "IX_ChargeOrders_ChargeTypeId");

            migrationBuilder.AlterColumn<string>(
                name: "Channel",
                table: "OrderPaymentChannels",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "Channel",
                table: "PaymentChannels",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PaymentChannels",
                table: "PaymentChannels",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChargeOrders",
                table: "ChargeOrders",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeOrders_ChargeTypes_ChargeTypeId",
                table: "ChargeOrders",
                column: "ChargeTypeId",
                principalTable: "ChargeTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeOrders_OrderCharges_OrderChargeId",
                table: "ChargeOrders",
                column: "OrderChargeId",
                principalTable: "OrderCharges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeOrders_Orders_OrderId",
                table: "ChargeOrders",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentChannels_OrderPaymentChannels_OrderPaymentChannelId",
                table: "PaymentChannels",
                column: "OrderPaymentChannelId",
                principalTable: "OrderPaymentChannels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentChannels_Orders_OrderId",
                table: "PaymentChannels",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentChannels_Restaurants_RestaurantId",
                table: "PaymentChannels",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargeOrders_ChargeTypes_ChargeTypeId",
                table: "ChargeOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeOrders_OrderCharges_OrderChargeId",
                table: "ChargeOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeOrders_Orders_OrderId",
                table: "ChargeOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentChannels_OrderPaymentChannels_OrderPaymentChannelId",
                table: "PaymentChannels");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentChannels_Orders_OrderId",
                table: "PaymentChannels");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentChannels_Restaurants_RestaurantId",
                table: "PaymentChannels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PaymentChannels",
                table: "PaymentChannels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ChargeOrders",
                table: "ChargeOrders");

            migrationBuilder.RenameTable(
                name: "PaymentChannels",
                newName: "PaymentChannel");

            migrationBuilder.RenameTable(
                name: "ChargeOrders",
                newName: "ChargeOrder");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentChannels_RestaurantId",
                table: "PaymentChannel",
                newName: "IX_PaymentChannel_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentChannels_OrderPaymentChannelId",
                table: "PaymentChannel",
                newName: "IX_PaymentChannel_OrderPaymentChannelId");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentChannels_OrderId",
                table: "PaymentChannel",
                newName: "IX_PaymentChannel_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ChargeOrders_OrderId",
                table: "ChargeOrder",
                newName: "IX_ChargeOrder_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ChargeOrders_OrderChargeId",
                table: "ChargeOrder",
                newName: "IX_ChargeOrder_OrderChargeId");

            migrationBuilder.RenameIndex(
                name: "IX_ChargeOrders_ChargeTypeId",
                table: "ChargeOrder",
                newName: "IX_ChargeOrder_ChargeTypeId");

            migrationBuilder.AlterColumn<int>(
                name: "Channel",
                table: "OrderPaymentChannels",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Channel",
                table: "PaymentChannel",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PaymentChannel",
                table: "PaymentChannel",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChargeOrder",
                table: "ChargeOrder",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeOrder_ChargeTypes_ChargeTypeId",
                table: "ChargeOrder",
                column: "ChargeTypeId",
                principalTable: "ChargeTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeOrder_OrderCharges_OrderChargeId",
                table: "ChargeOrder",
                column: "OrderChargeId",
                principalTable: "OrderCharges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeOrder_Orders_OrderId",
                table: "ChargeOrder",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentChannel_OrderPaymentChannels_OrderPaymentChannelId",
                table: "PaymentChannel",
                column: "OrderPaymentChannelId",
                principalTable: "OrderPaymentChannels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentChannel_Orders_OrderId",
                table: "PaymentChannel",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentChannel_Restaurants_RestaurantId",
                table: "PaymentChannel",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }
    }
}
