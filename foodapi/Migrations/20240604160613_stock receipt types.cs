using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class stockreceipttypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemTransformation_ItemStoreLocations_ItemStoreId",
                table: "ItemTransformation");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemTransformation_Transformation_TransformationId",
                table: "ItemTransformation");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemTransformation_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemTransformation");

            migrationBuilder.DropForeignKey(
                name: "FK_StockLogs_Transformation_TransformationId",
                table: "StockLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_Transformation_AspNetUsers_UserId",
                table: "Transformation");

            migrationBuilder.DropForeignKey(
                name: "FK_Transformation_Items_RecipeId",
                table: "Transformation");

            migrationBuilder.DropForeignKey(
                name: "FK_Transformation_Locations_StoreLocationId",
                table: "Transformation");

            migrationBuilder.DropForeignKey(
                name: "FK_Transformation_Restaurants_RestaurantId",
                table: "Transformation");

            migrationBuilder.DropForeignKey(
                name: "FK_Transformation_RevenueCenters_RevenueCenterId",
                table: "Transformation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transformation",
                table: "Transformation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemTransformation",
                table: "ItemTransformation");

            migrationBuilder.RenameTable(
                name: "Transformation",
                newName: "Transformations");

            migrationBuilder.RenameTable(
                name: "ItemTransformation",
                newName: "ItemTransformations");

            migrationBuilder.RenameIndex(
                name: "IX_Transformation_UserId",
                table: "Transformations",
                newName: "IX_Transformations_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Transformation_StoreLocationId",
                table: "Transformations",
                newName: "IX_Transformations_StoreLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Transformation_RevenueCenterId",
                table: "Transformations",
                newName: "IX_Transformations_RevenueCenterId");

            migrationBuilder.RenameIndex(
                name: "IX_Transformation_RestaurantId",
                table: "Transformations",
                newName: "IX_Transformations_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_Transformation_RecipeId",
                table: "Transformations",
                newName: "IX_Transformations_RecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemTransformation_UnitOfMeasurementId",
                table: "ItemTransformations",
                newName: "IX_ItemTransformations_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemTransformation_TransformationId",
                table: "ItemTransformations",
                newName: "IX_ItemTransformations_TransformationId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemTransformation_ItemStoreId",
                table: "ItemTransformations",
                newName: "IX_ItemTransformations_ItemStoreId");

            migrationBuilder.AddColumn<string>(
                name: "ReceiptType",
                table: "PurchaseReceipts",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transformations",
                table: "Transformations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemTransformations",
                table: "ItemTransformations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemTransformations_ItemStoreLocations_ItemStoreId",
                table: "ItemTransformations",
                column: "ItemStoreId",
                principalTable: "ItemStoreLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemTransformations_Transformations_TransformationId",
                table: "ItemTransformations",
                column: "TransformationId",
                principalTable: "Transformations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemTransformations_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemTransformations",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StockLogs_Transformations_TransformationId",
                table: "StockLogs",
                column: "TransformationId",
                principalTable: "Transformations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transformations_AspNetUsers_UserId",
                table: "Transformations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transformations_Items_RecipeId",
                table: "Transformations",
                column: "RecipeId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transformations_Locations_StoreLocationId",
                table: "Transformations",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transformations_Restaurants_RestaurantId",
                table: "Transformations",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transformations_RevenueCenters_RevenueCenterId",
                table: "Transformations",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemTransformations_ItemStoreLocations_ItemStoreId",
                table: "ItemTransformations");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemTransformations_Transformations_TransformationId",
                table: "ItemTransformations");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemTransformations_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemTransformations");

            migrationBuilder.DropForeignKey(
                name: "FK_StockLogs_Transformations_TransformationId",
                table: "StockLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_Transformations_AspNetUsers_UserId",
                table: "Transformations");

            migrationBuilder.DropForeignKey(
                name: "FK_Transformations_Items_RecipeId",
                table: "Transformations");

            migrationBuilder.DropForeignKey(
                name: "FK_Transformations_Locations_StoreLocationId",
                table: "Transformations");

            migrationBuilder.DropForeignKey(
                name: "FK_Transformations_Restaurants_RestaurantId",
                table: "Transformations");

            migrationBuilder.DropForeignKey(
                name: "FK_Transformations_RevenueCenters_RevenueCenterId",
                table: "Transformations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transformations",
                table: "Transformations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemTransformations",
                table: "ItemTransformations");

            migrationBuilder.DropColumn(
                name: "ReceiptType",
                table: "PurchaseReceipts");

            migrationBuilder.RenameTable(
                name: "Transformations",
                newName: "Transformation");

            migrationBuilder.RenameTable(
                name: "ItemTransformations",
                newName: "ItemTransformation");

            migrationBuilder.RenameIndex(
                name: "IX_Transformations_UserId",
                table: "Transformation",
                newName: "IX_Transformation_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Transformations_StoreLocationId",
                table: "Transformation",
                newName: "IX_Transformation_StoreLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Transformations_RevenueCenterId",
                table: "Transformation",
                newName: "IX_Transformation_RevenueCenterId");

            migrationBuilder.RenameIndex(
                name: "IX_Transformations_RestaurantId",
                table: "Transformation",
                newName: "IX_Transformation_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_Transformations_RecipeId",
                table: "Transformation",
                newName: "IX_Transformation_RecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemTransformations_UnitOfMeasurementId",
                table: "ItemTransformation",
                newName: "IX_ItemTransformation_UnitOfMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemTransformations_TransformationId",
                table: "ItemTransformation",
                newName: "IX_ItemTransformation_TransformationId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemTransformations_ItemStoreId",
                table: "ItemTransformation",
                newName: "IX_ItemTransformation_ItemStoreId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transformation",
                table: "Transformation",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemTransformation",
                table: "ItemTransformation",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemTransformation_ItemStoreLocations_ItemStoreId",
                table: "ItemTransformation",
                column: "ItemStoreId",
                principalTable: "ItemStoreLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemTransformation_Transformation_TransformationId",
                table: "ItemTransformation",
                column: "TransformationId",
                principalTable: "Transformation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemTransformation_UnitOfMeasurements_UnitOfMeasurementId",
                table: "ItemTransformation",
                column: "UnitOfMeasurementId",
                principalTable: "UnitOfMeasurements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StockLogs_Transformation_TransformationId",
                table: "StockLogs",
                column: "TransformationId",
                principalTable: "Transformation",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transformation_AspNetUsers_UserId",
                table: "Transformation",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transformation_Items_RecipeId",
                table: "Transformation",
                column: "RecipeId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transformation_Locations_StoreLocationId",
                table: "Transformation",
                column: "StoreLocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transformation_Restaurants_RestaurantId",
                table: "Transformation",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transformation_RevenueCenters_RevenueCenterId",
                table: "Transformation",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
