using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class newproddbfix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemComponents_ItemComponentBody_ItemBodyId",
                table: "ItemComponents");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemComponents_Items_ItemId",
                table: "ItemComponents");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackageSources_ItemPackages_ItemPackageId",
                table: "ItemPackageSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackageSources_Sources_SourceId",
                table: "ItemPackageSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParentBodies_ItemParents_ItemParentId",
                table: "ItemParentBodies");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParentBodies_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemParentBodies");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParentBodies_Items_ItemId",
                table: "ItemParentBodies");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemRecipeSources_ItemRecipes_ItemRecipeId",
                table: "ItemRecipeSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemRecipeSources_Sources_SourceId",
                table: "ItemRecipeSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSources_Items_ItemId",
                table: "ItemSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSources_Sources_SourceId",
                table: "ItemSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemVendors_Items_ItemId",
                table: "ItemVendors");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemVendors_Vendors_VendorId",
                table: "ItemVendors");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageItems_ItemPackages_ItemPackageId",
                table: "PackageItems");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageItems_ItemPreparationAreas_ItemPreparationAreaId",
                table: "PackageItems");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageItems_Items_ItemId",
                table: "PackageItems");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageParentItems_ItemPackages_ItemPackageId",
                table: "PackageParentItems");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageParentItems_ItemParents_ItemParentId",
                table: "PackageParentItems");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageRevenueCenter_ItemPackages_ItemPackageId",
                table: "PackageRevenueCenter");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageRevenueCenter_RevenueCenters_RevenueCenterId",
                table: "PackageRevenueCenter");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentRecipes_ItemParents_ItemParentId",
                table: "ParentRecipes");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentRecipes_ItemRecipes_ItemRecipeId",
                table: "ParentRecipes");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentRevenueCenter_ItemParents_ItemParentId",
                table: "ParentRevenueCenter");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentRevenueCenter_RevenueCenters_RevenueCenterId",
                table: "ParentRevenueCenter");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeItems_ItemRecipes_ItemRecipeId",
                table: "RecipeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeItems_Items_ItemId",
                table: "RecipeItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecipeItems",
                table: "RecipeItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ParentRevenueCenter",
                table: "ParentRevenueCenter");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ParentRecipes",
                table: "ParentRecipes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PackageRevenueCenter",
                table: "PackageRevenueCenter");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PackageParentItems",
                table: "PackageParentItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PackageItems",
                table: "PackageItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemVendors",
                table: "ItemVendors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemSources",
                table: "ItemSources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemRecipeSources",
                table: "ItemRecipeSources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemParentBodies",
                table: "ItemParentBodies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemPackageSources",
                table: "ItemPackageSources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemComponents",
                table: "ItemComponents");

            migrationBuilder.RenameTable(
                name: "RecipeItems",
                newName: "RecipeItem");

            migrationBuilder.RenameTable(
                name: "ParentRevenueCenter",
                newName: "ParentRevCenters");

            migrationBuilder.RenameTable(
                name: "ParentRecipes",
                newName: "ParentRecipe");

            migrationBuilder.RenameTable(
                name: "PackageRevenueCenter",
                newName: "PackageRevCenters");

            migrationBuilder.RenameTable(
                name: "PackageParentItems",
                newName: "PackageParentItem");

            migrationBuilder.RenameTable(
                name: "PackageItems",
                newName: "PackageItem");

            migrationBuilder.RenameTable(
                name: "ItemVendors",
                newName: "ItemVendor");

            migrationBuilder.RenameTable(
                name: "ItemSources",
                newName: "ItemSource");

            migrationBuilder.RenameTable(
                name: "ItemRecipeSources",
                newName: "ItemRecipeSource");

            migrationBuilder.RenameTable(
                name: "ItemParentBodies",
                newName: "ItemParentBody");

            migrationBuilder.RenameTable(
                name: "ItemPackageSources",
                newName: "ItemPackageSource");

            migrationBuilder.RenameTable(
                name: "ItemComponents",
                newName: "ItemComponent");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeItems_ItemRecipeId",
                table: "RecipeItem",
                newName: "IX_RecipeItem_ItemRecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeItems_ItemId",
                table: "RecipeItem",
                newName: "IX_RecipeItem_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ParentRevenueCenter_RevenueCenterId",
                table: "ParentRevCenters",
                newName: "IX_ParentRevCenters_RevenueCenterId");

            migrationBuilder.RenameIndex(
                name: "IX_ParentRevenueCenter_ItemParentId",
                table: "ParentRevCenters",
                newName: "IX_ParentRevCenters_ItemParentId");

            migrationBuilder.RenameIndex(
                name: "IX_ParentRecipes_ItemRecipeId",
                table: "ParentRecipe",
                newName: "IX_ParentRecipe_ItemRecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_ParentRecipes_ItemParentId",
                table: "ParentRecipe",
                newName: "IX_ParentRecipe_ItemParentId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageRevenueCenter_RevenueCenterId",
                table: "PackageRevCenters",
                newName: "IX_PackageRevCenters_RevenueCenterId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageRevenueCenter_ItemPackageId",
                table: "PackageRevCenters",
                newName: "IX_PackageRevCenters_ItemPackageId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageParentItems_ItemParentId",
                table: "PackageParentItem",
                newName: "IX_PackageParentItem_ItemParentId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageParentItems_ItemPackageId",
                table: "PackageParentItem",
                newName: "IX_PackageParentItem_ItemPackageId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageItems_ItemPreparationAreaId",
                table: "PackageItem",
                newName: "IX_PackageItem_ItemPreparationAreaId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageItems_ItemPackageId",
                table: "PackageItem",
                newName: "IX_PackageItem_ItemPackageId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageItems_ItemId",
                table: "PackageItem",
                newName: "IX_PackageItem_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemVendors_VendorId",
                table: "ItemVendor",
                newName: "IX_ItemVendor_VendorId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemVendors_ItemId",
                table: "ItemVendor",
                newName: "IX_ItemVendor_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemSources_SourceId",
                table: "ItemSource",
                newName: "IX_ItemSource_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemSources_ItemId",
                table: "ItemSource",
                newName: "IX_ItemSource_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemRecipeSources_SourceId",
                table: "ItemRecipeSource",
                newName: "IX_ItemRecipeSource_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemRecipeSources_ItemRecipeId",
                table: "ItemRecipeSource",
                newName: "IX_ItemRecipeSource_ItemRecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemParentBodies_ItemPreparationAreaId",
                table: "ItemParentBody",
                newName: "IX_ItemParentBody_ItemPreparationAreaId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemParentBodies_ItemParentId",
                table: "ItemParentBody",
                newName: "IX_ItemParentBody_ItemParentId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemParentBodies_ItemId",
                table: "ItemParentBody",
                newName: "IX_ItemParentBody_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPackageSources_SourceId",
                table: "ItemPackageSource",
                newName: "IX_ItemPackageSource_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPackageSources_ItemPackageId",
                table: "ItemPackageSource",
                newName: "IX_ItemPackageSource_ItemPackageId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemComponents_ItemId",
                table: "ItemComponent",
                newName: "IX_ItemComponent_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemComponents_ItemBodyId",
                table: "ItemComponent",
                newName: "IX_ItemComponent_ItemBodyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecipeItem",
                table: "RecipeItem",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ParentRevCenters",
                table: "ParentRevCenters",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ParentRecipe",
                table: "ParentRecipe",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PackageRevCenters",
                table: "PackageRevCenters",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PackageParentItem",
                table: "PackageParentItem",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PackageItem",
                table: "PackageItem",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemVendor",
                table: "ItemVendor",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemSource",
                table: "ItemSource",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemRecipeSource",
                table: "ItemRecipeSource",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemParentBody",
                table: "ItemParentBody",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemPackageSource",
                table: "ItemPackageSource",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemComponent",
                table: "ItemComponent",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemComponent_ItemComponentBody_ItemBodyId",
                table: "ItemComponent",
                column: "ItemBodyId",
                principalTable: "ItemComponentBody",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemComponent_Items_ItemId",
                table: "ItemComponent",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackageSource_ItemPackages_ItemPackageId",
                table: "ItemPackageSource",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackageSource_Sources_SourceId",
                table: "ItemPackageSource",
                column: "SourceId",
                principalTable: "Sources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParentBody_ItemParents_ItemParentId",
                table: "ItemParentBody",
                column: "ItemParentId",
                principalTable: "ItemParents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParentBody_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemParentBody",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParentBody_Items_ItemId",
                table: "ItemParentBody",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemRecipeSource_ItemRecipes_ItemRecipeId",
                table: "ItemRecipeSource",
                column: "ItemRecipeId",
                principalTable: "ItemRecipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemRecipeSource_Sources_SourceId",
                table: "ItemRecipeSource",
                column: "SourceId",
                principalTable: "Sources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemSource_Items_ItemId",
                table: "ItemSource",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemSource_Sources_SourceId",
                table: "ItemSource",
                column: "SourceId",
                principalTable: "Sources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemVendor_Items_ItemId",
                table: "ItemVendor",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemVendor_Vendors_VendorId",
                table: "ItemVendor",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageItem_ItemPackages_ItemPackageId",
                table: "PackageItem",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageItem_ItemPreparationAreas_ItemPreparationAreaId",
                table: "PackageItem",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageItem_Items_ItemId",
                table: "PackageItem",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageParentItem_ItemPackages_ItemPackageId",
                table: "PackageParentItem",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageParentItem_ItemParents_ItemParentId",
                table: "PackageParentItem",
                column: "ItemParentId",
                principalTable: "ItemParents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageRevCenters_ItemPackages_ItemPackageId",
                table: "PackageRevCenters",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageRevCenters_RevenueCenters_RevenueCenterId",
                table: "PackageRevCenters",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ParentRecipe_ItemParents_ItemParentId",
                table: "ParentRecipe",
                column: "ItemParentId",
                principalTable: "ItemParents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ParentRecipe_ItemRecipes_ItemRecipeId",
                table: "ParentRecipe",
                column: "ItemRecipeId",
                principalTable: "ItemRecipes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ParentRevCenters_ItemParents_ItemParentId",
                table: "ParentRevCenters",
                column: "ItemParentId",
                principalTable: "ItemParents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ParentRevCenters_RevenueCenters_RevenueCenterId",
                table: "ParentRevCenters",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeItem_ItemRecipes_ItemRecipeId",
                table: "RecipeItem",
                column: "ItemRecipeId",
                principalTable: "ItemRecipes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeItem_Items_ItemId",
                table: "RecipeItem",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemComponent_ItemComponentBody_ItemBodyId",
                table: "ItemComponent");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemComponent_Items_ItemId",
                table: "ItemComponent");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackageSource_ItemPackages_ItemPackageId",
                table: "ItemPackageSource");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackageSource_Sources_SourceId",
                table: "ItemPackageSource");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParentBody_ItemParents_ItemParentId",
                table: "ItemParentBody");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParentBody_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemParentBody");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemParentBody_Items_ItemId",
                table: "ItemParentBody");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemRecipeSource_ItemRecipes_ItemRecipeId",
                table: "ItemRecipeSource");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemRecipeSource_Sources_SourceId",
                table: "ItemRecipeSource");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSource_Items_ItemId",
                table: "ItemSource");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSource_Sources_SourceId",
                table: "ItemSource");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemVendor_Items_ItemId",
                table: "ItemVendor");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemVendor_Vendors_VendorId",
                table: "ItemVendor");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageItem_ItemPackages_ItemPackageId",
                table: "PackageItem");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageItem_ItemPreparationAreas_ItemPreparationAreaId",
                table: "PackageItem");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageItem_Items_ItemId",
                table: "PackageItem");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageParentItem_ItemPackages_ItemPackageId",
                table: "PackageParentItem");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageParentItem_ItemParents_ItemParentId",
                table: "PackageParentItem");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageRevCenters_ItemPackages_ItemPackageId",
                table: "PackageRevCenters");

            migrationBuilder.DropForeignKey(
                name: "FK_PackageRevCenters_RevenueCenters_RevenueCenterId",
                table: "PackageRevCenters");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentRecipe_ItemParents_ItemParentId",
                table: "ParentRecipe");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentRecipe_ItemRecipes_ItemRecipeId",
                table: "ParentRecipe");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentRevCenters_ItemParents_ItemParentId",
                table: "ParentRevCenters");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentRevCenters_RevenueCenters_RevenueCenterId",
                table: "ParentRevCenters");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeItem_ItemRecipes_ItemRecipeId",
                table: "RecipeItem");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeItem_Items_ItemId",
                table: "RecipeItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecipeItem",
                table: "RecipeItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ParentRevCenters",
                table: "ParentRevCenters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ParentRecipe",
                table: "ParentRecipe");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PackageRevCenters",
                table: "PackageRevCenters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PackageParentItem",
                table: "PackageParentItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PackageItem",
                table: "PackageItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemVendor",
                table: "ItemVendor");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemSource",
                table: "ItemSource");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemRecipeSource",
                table: "ItemRecipeSource");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemParentBody",
                table: "ItemParentBody");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemPackageSource",
                table: "ItemPackageSource");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemComponent",
                table: "ItemComponent");

            migrationBuilder.RenameTable(
                name: "RecipeItem",
                newName: "RecipeItems");

            migrationBuilder.RenameTable(
                name: "ParentRevCenters",
                newName: "ParentRevenueCenter");

            migrationBuilder.RenameTable(
                name: "ParentRecipe",
                newName: "ParentRecipes");

            migrationBuilder.RenameTable(
                name: "PackageRevCenters",
                newName: "PackageRevenueCenter");

            migrationBuilder.RenameTable(
                name: "PackageParentItem",
                newName: "PackageParentItems");

            migrationBuilder.RenameTable(
                name: "PackageItem",
                newName: "PackageItems");

            migrationBuilder.RenameTable(
                name: "ItemVendor",
                newName: "ItemVendors");

            migrationBuilder.RenameTable(
                name: "ItemSource",
                newName: "ItemSources");

            migrationBuilder.RenameTable(
                name: "ItemRecipeSource",
                newName: "ItemRecipeSources");

            migrationBuilder.RenameTable(
                name: "ItemParentBody",
                newName: "ItemParentBodies");

            migrationBuilder.RenameTable(
                name: "ItemPackageSource",
                newName: "ItemPackageSources");

            migrationBuilder.RenameTable(
                name: "ItemComponent",
                newName: "ItemComponents");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeItem_ItemRecipeId",
                table: "RecipeItems",
                newName: "IX_RecipeItems_ItemRecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeItem_ItemId",
                table: "RecipeItems",
                newName: "IX_RecipeItems_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ParentRevCenters_RevenueCenterId",
                table: "ParentRevenueCenter",
                newName: "IX_ParentRevenueCenter_RevenueCenterId");

            migrationBuilder.RenameIndex(
                name: "IX_ParentRevCenters_ItemParentId",
                table: "ParentRevenueCenter",
                newName: "IX_ParentRevenueCenter_ItemParentId");

            migrationBuilder.RenameIndex(
                name: "IX_ParentRecipe_ItemRecipeId",
                table: "ParentRecipes",
                newName: "IX_ParentRecipes_ItemRecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_ParentRecipe_ItemParentId",
                table: "ParentRecipes",
                newName: "IX_ParentRecipes_ItemParentId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageRevCenters_RevenueCenterId",
                table: "PackageRevenueCenter",
                newName: "IX_PackageRevenueCenter_RevenueCenterId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageRevCenters_ItemPackageId",
                table: "PackageRevenueCenter",
                newName: "IX_PackageRevenueCenter_ItemPackageId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageParentItem_ItemParentId",
                table: "PackageParentItems",
                newName: "IX_PackageParentItems_ItemParentId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageParentItem_ItemPackageId",
                table: "PackageParentItems",
                newName: "IX_PackageParentItems_ItemPackageId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageItem_ItemPreparationAreaId",
                table: "PackageItems",
                newName: "IX_PackageItems_ItemPreparationAreaId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageItem_ItemPackageId",
                table: "PackageItems",
                newName: "IX_PackageItems_ItemPackageId");

            migrationBuilder.RenameIndex(
                name: "IX_PackageItem_ItemId",
                table: "PackageItems",
                newName: "IX_PackageItems_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemVendor_VendorId",
                table: "ItemVendors",
                newName: "IX_ItemVendors_VendorId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemVendor_ItemId",
                table: "ItemVendors",
                newName: "IX_ItemVendors_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemSource_SourceId",
                table: "ItemSources",
                newName: "IX_ItemSources_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemSource_ItemId",
                table: "ItemSources",
                newName: "IX_ItemSources_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemRecipeSource_SourceId",
                table: "ItemRecipeSources",
                newName: "IX_ItemRecipeSources_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemRecipeSource_ItemRecipeId",
                table: "ItemRecipeSources",
                newName: "IX_ItemRecipeSources_ItemRecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemParentBody_ItemPreparationAreaId",
                table: "ItemParentBodies",
                newName: "IX_ItemParentBodies_ItemPreparationAreaId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemParentBody_ItemParentId",
                table: "ItemParentBodies",
                newName: "IX_ItemParentBodies_ItemParentId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemParentBody_ItemId",
                table: "ItemParentBodies",
                newName: "IX_ItemParentBodies_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPackageSource_SourceId",
                table: "ItemPackageSources",
                newName: "IX_ItemPackageSources_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPackageSource_ItemPackageId",
                table: "ItemPackageSources",
                newName: "IX_ItemPackageSources_ItemPackageId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemComponent_ItemId",
                table: "ItemComponents",
                newName: "IX_ItemComponents_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemComponent_ItemBodyId",
                table: "ItemComponents",
                newName: "IX_ItemComponents_ItemBodyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecipeItems",
                table: "RecipeItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ParentRevenueCenter",
                table: "ParentRevenueCenter",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ParentRecipes",
                table: "ParentRecipes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PackageRevenueCenter",
                table: "PackageRevenueCenter",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PackageParentItems",
                table: "PackageParentItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PackageItems",
                table: "PackageItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemVendors",
                table: "ItemVendors",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemSources",
                table: "ItemSources",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemRecipeSources",
                table: "ItemRecipeSources",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemParentBodies",
                table: "ItemParentBodies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemPackageSources",
                table: "ItemPackageSources",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemComponents",
                table: "ItemComponents",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemComponents_ItemComponentBody_ItemBodyId",
                table: "ItemComponents",
                column: "ItemBodyId",
                principalTable: "ItemComponentBody",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemComponents_Items_ItemId",
                table: "ItemComponents",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackageSources_ItemPackages_ItemPackageId",
                table: "ItemPackageSources",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackageSources_Sources_SourceId",
                table: "ItemPackageSources",
                column: "SourceId",
                principalTable: "Sources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParentBodies_ItemParents_ItemParentId",
                table: "ItemParentBodies",
                column: "ItemParentId",
                principalTable: "ItemParents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParentBodies_ItemPreparationAreas_ItemPreparationAreaId",
                table: "ItemParentBodies",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemParentBodies_Items_ItemId",
                table: "ItemParentBodies",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemRecipeSources_ItemRecipes_ItemRecipeId",
                table: "ItemRecipeSources",
                column: "ItemRecipeId",
                principalTable: "ItemRecipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemRecipeSources_Sources_SourceId",
                table: "ItemRecipeSources",
                column: "SourceId",
                principalTable: "Sources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemSources_Items_ItemId",
                table: "ItemSources",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemSources_Sources_SourceId",
                table: "ItemSources",
                column: "SourceId",
                principalTable: "Sources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemVendors_Items_ItemId",
                table: "ItemVendors",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemVendors_Vendors_VendorId",
                table: "ItemVendors",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageItems_ItemPackages_ItemPackageId",
                table: "PackageItems",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageItems_ItemPreparationAreas_ItemPreparationAreaId",
                table: "PackageItems",
                column: "ItemPreparationAreaId",
                principalTable: "ItemPreparationAreas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageItems_Items_ItemId",
                table: "PackageItems",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageParentItems_ItemPackages_ItemPackageId",
                table: "PackageParentItems",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageParentItems_ItemParents_ItemParentId",
                table: "PackageParentItems",
                column: "ItemParentId",
                principalTable: "ItemParents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageRevenueCenter_ItemPackages_ItemPackageId",
                table: "PackageRevenueCenter",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackageRevenueCenter_RevenueCenters_RevenueCenterId",
                table: "PackageRevenueCenter",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ParentRecipes_ItemParents_ItemParentId",
                table: "ParentRecipes",
                column: "ItemParentId",
                principalTable: "ItemParents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ParentRecipes_ItemRecipes_ItemRecipeId",
                table: "ParentRecipes",
                column: "ItemRecipeId",
                principalTable: "ItemRecipes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ParentRevenueCenter_ItemParents_ItemParentId",
                table: "ParentRevenueCenter",
                column: "ItemParentId",
                principalTable: "ItemParents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ParentRevenueCenter_RevenueCenters_RevenueCenterId",
                table: "ParentRevenueCenter",
                column: "RevenueCenterId",
                principalTable: "RevenueCenters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeItems_ItemRecipes_ItemRecipeId",
                table: "RecipeItems",
                column: "ItemRecipeId",
                principalTable: "ItemRecipes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeItems_Items_ItemId",
                table: "RecipeItems",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");
        }
    }
}
