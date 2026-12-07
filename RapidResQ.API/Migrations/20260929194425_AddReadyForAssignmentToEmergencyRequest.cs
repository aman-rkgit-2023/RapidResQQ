using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RapidResQ.API.Migrations
{
    /// <inheritdoc />
    public partial class AddReadyForAssignmentToEmergencyRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ReadyForAssignment",
                table: "EmergencyRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReadyForAssignment",
                table: "EmergencyRequests");
        }
    }
}
