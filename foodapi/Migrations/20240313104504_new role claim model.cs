using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class newroleclaimmodel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RolesClaims_FERoles_UserRoleId",
                table: "RolesClaims");

            migrationBuilder.DropIndex(
                name: "IX_RolesClaims_UserRoleId",
                table: "RolesClaims");

            migrationBuilder.DropColumn(
                name: "UserRoleId",
                table: "RolesClaims");

            migrationBuilder.CreateIndex(
                name: "IX_RolesClaims_RoleId",
                table: "RolesClaims",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_RolesClaims_FERoles_RoleId",
                table: "RolesClaims",
                column: "RoleId",
                principalTable: "FERoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RolesClaims_FERoles_RoleId",
                table: "RolesClaims");

            migrationBuilder.DropIndex(
                name: "IX_RolesClaims_RoleId",
                table: "RolesClaims");

            migrationBuilder.AddColumn<string>(
                name: "UserRoleId",
                table: "RolesClaims",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolesClaims_UserRoleId",
                table: "RolesClaims",
                column: "UserRoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_RolesClaims_FERoles_UserRoleId",
                table: "RolesClaims",
                column: "UserRoleId",
                principalTable: "FERoles",
                principalColumn: "Id");
        }
    }
}
