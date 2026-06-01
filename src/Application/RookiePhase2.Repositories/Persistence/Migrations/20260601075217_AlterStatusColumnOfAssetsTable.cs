using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RookiePhase2.Repositories.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AlterStatusColumnOfAssetsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "DeleterId",
                table: "Assets");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Assets",
                newName: "State");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Assets",
                newName: "AssetName");

            migrationBuilder.AddColumn<int>(
                name: "Location",
                table: "Assets",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Location",
                table: "Assets");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "Assets",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "AssetName",
                table: "Assets",
                newName: "Name");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Assets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeleterId",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
