using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourismApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOwnershipCols : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerUserId",
                table: "TravelPackages",
                type: "TEXT",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerUserId",
                table: "TravelAgencies",
                type: "TEXT",
                maxLength: 450,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "TravelPackages");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "TravelAgencies");
        }
    }
}
