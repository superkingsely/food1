using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class sources : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackageSource_ItemPackages_ItemPackageId",
                table: "ItemPackageSource");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackageSource_Source_SourceId",
                table: "ItemPackageSource");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSource_Items_ItemId",
                table: "ItemSource");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSource_Source_SourceId",
                table: "ItemSource");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Source",
                table: "Source");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemSource",
                table: "ItemSource");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemPackageSource",
                table: "ItemPackageSource");

            migrationBuilder.RenameTable(
                name: "Source",
                newName: "Sources");

            migrationBuilder.RenameTable(
                name: "ItemSource",
                newName: "ItemSources");

            migrationBuilder.RenameTable(
                name: "ItemPackageSource",
                newName: "ItemPackageSources");

            migrationBuilder.RenameIndex(
                name: "IX_ItemSource_SourceId",
                table: "ItemSources",
                newName: "IX_ItemSources_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemSource_ItemId",
                table: "ItemSources",
                newName: "IX_ItemSources_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPackageSource_SourceId",
                table: "ItemPackageSources",
                newName: "IX_ItemPackageSources_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPackageSource_ItemPackageId",
                table: "ItemPackageSources",
                newName: "IX_ItemPackageSources_ItemPackageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Sources",
                table: "Sources",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemSources",
                table: "ItemSources",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemPackageSources",
                table: "ItemPackageSources",
                column: "Id");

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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackageSources_ItemPackages_ItemPackageId",
                table: "ItemPackageSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemPackageSources_Sources_SourceId",
                table: "ItemPackageSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSources_Items_ItemId",
                table: "ItemSources");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemSources_Sources_SourceId",
                table: "ItemSources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Sources",
                table: "Sources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemSources",
                table: "ItemSources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemPackageSources",
                table: "ItemPackageSources");

            migrationBuilder.RenameTable(
                name: "Sources",
                newName: "Source");

            migrationBuilder.RenameTable(
                name: "ItemSources",
                newName: "ItemSource");

            migrationBuilder.RenameTable(
                name: "ItemPackageSources",
                newName: "ItemPackageSource");

            migrationBuilder.RenameIndex(
                name: "IX_ItemSources_SourceId",
                table: "ItemSource",
                newName: "IX_ItemSource_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemSources_ItemId",
                table: "ItemSource",
                newName: "IX_ItemSource_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPackageSources_SourceId",
                table: "ItemPackageSource",
                newName: "IX_ItemPackageSource_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemPackageSources_ItemPackageId",
                table: "ItemPackageSource",
                newName: "IX_ItemPackageSource_ItemPackageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Source",
                table: "Source",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemSource",
                table: "ItemSource",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemPackageSource",
                table: "ItemPackageSource",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackageSource_ItemPackages_ItemPackageId",
                table: "ItemPackageSource",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemPackageSource_Source_SourceId",
                table: "ItemPackageSource",
                column: "SourceId",
                principalTable: "Source",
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
                name: "FK_ItemSource_Source_SourceId",
                table: "ItemSource",
                column: "SourceId",
                principalTable: "Source",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
