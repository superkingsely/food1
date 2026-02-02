using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class ThirdParty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FoodOrderVariance",
                table: "Sessions",
                newName: "ThirdPartyVariance");

            migrationBuilder.RenameColumn(
                name: "ExpectedFoodOrder",
                table: "Sessions",
                newName: "ExpectedThirdParty");

            migrationBuilder.RenameColumn(
                name: "ActualFoodOrder",
                table: "Sessions",
                newName: "ActualThirdParty");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ThirdPartyVariance",
                table: "Sessions",
                newName: "FoodOrderVariance");

            migrationBuilder.RenameColumn(
                name: "ExpectedThirdParty",
                table: "Sessions",
                newName: "ExpectedFoodOrder");

            migrationBuilder.RenameColumn(
                name: "ActualThirdParty",
                table: "Sessions",
                newName: "ActualFoodOrder");
        }
    }
}
