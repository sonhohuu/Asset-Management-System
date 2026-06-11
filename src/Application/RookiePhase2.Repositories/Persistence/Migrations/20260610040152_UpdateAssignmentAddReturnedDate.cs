using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RookiePhase2.Repositories.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAssignmentAddReturnedDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ReturnedDate",
                table: "Assignments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReturnedDate",
                table: "Assignments");
        }
    }
}
