using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RapidResQ.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCrewLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                table: "AmbulanceCrew",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                table: "AmbulanceCrew",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "AmbulanceCrew");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "AmbulanceCrew");
        }
    }
}
