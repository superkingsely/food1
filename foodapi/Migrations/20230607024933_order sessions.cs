using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class ordersessions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderPaymentChannels_Transactions_OrderTransactionId",
                table: "OrderPaymentChannels");

            migrationBuilder.DropIndex(
                name: "IX_OrderPaymentChannels_OrderTransactionId",
                table: "OrderPaymentChannels");

            migrationBuilder.RenameColumn(
                name: "OrderTransactionId",
                table: "OrderPaymentChannels",
                newName: "TransactionType");

            migrationBuilder.AddColumn<string>(
                name: "SessionId",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionId",
                table: "OrderPaymentChannels",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_SessionId",
                table: "Orders",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderPaymentChannels_TransactionId",
                table: "OrderPaymentChannels",
                column: "TransactionId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderPaymentChannels_Transactions_TransactionId",
                table: "OrderPaymentChannels",
                column: "TransactionId",
                principalTable: "Transactions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Sessions_SessionId",
                table: "Orders",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderPaymentChannels_Transactions_TransactionId",
                table: "OrderPaymentChannels");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Sessions_SessionId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_SessionId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_OrderPaymentChannels_TransactionId",
                table: "OrderPaymentChannels");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                table: "OrderPaymentChannels");

            migrationBuilder.RenameColumn(
                name: "TransactionType",
                table: "OrderPaymentChannels",
                newName: "OrderTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderPaymentChannels_OrderTransactionId",
                table: "OrderPaymentChannels",
                column: "OrderTransactionId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderPaymentChannels_Transactions_OrderTransactionId",
                table: "OrderPaymentChannels",
                column: "OrderTransactionId",
                principalTable: "Transactions",
                principalColumn: "Id");
        }
    }
}
