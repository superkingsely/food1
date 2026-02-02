using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodEase.Migrations
{
    public partial class vendoronboarding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CACRegistrationNumber",
                table: "Vendors",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CACRegistrationProof",
                table: "Vendors",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<List<string>>(
                name: "DeliveryLocations",
                table: "Vendors",
                type: "text[]",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MenuList",
                table: "Vendors",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NafdacRegistrationNumber",
                table: "Vendors",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NafdacRegistrationProof",
                table: "Vendors",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductCategory",
                table: "Vendors",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryContact",
                table: "Vendors",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SocialMediaHandle",
                table: "Vendors",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxIdentificationNumber",
                table: "Vendors",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CACRegistrationNumber",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "CACRegistrationProof",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "DeliveryLocations",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "MenuList",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "NafdacRegistrationNumber",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "NafdacRegistrationProof",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "ProductCategory",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "SecondaryContact",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "SocialMediaHandle",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "TaxIdentificationNumber",
                table: "Vendors");
        }
    }
}
