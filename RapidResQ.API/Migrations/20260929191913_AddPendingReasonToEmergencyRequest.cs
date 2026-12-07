using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RapidResQ.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPendingReasonToEmergencyRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PendingReason",
                table: "EmergencyRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PendingReason",
                table: "EmergencyRequests");
        }
    }
}
