using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RapidResQ.API.Migrations
{
    /// <inheritdoc />
    public partial class CreateEmergencyRequestTimelineTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmergencyRequestTimelines",
                columns: table => new
                {
                    TimelineId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyRequestTimelines", x => x.TimelineId);
                    table.ForeignKey(
                        name: "FK_EmergencyRequestTimelines_EmergencyRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "EmergencyRequests",
                        principalColumn: "RequestId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyRequestTimelines_RequestId",
                table: "EmergencyRequestTimelines",
                column: "RequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmergencyRequestTimelines");
        }
    }
}
