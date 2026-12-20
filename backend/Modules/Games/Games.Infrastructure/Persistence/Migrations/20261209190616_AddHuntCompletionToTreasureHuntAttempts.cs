using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHuntCompletionToTreasureHuntAttempts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                schema: "games",
                table: "TreasureHuntAttempts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid[]>(
                name: "DiscoveredPointIds",
                schema: "games",
                table: "TreasureHuntAttempts",
                type: "uuid[]",
                nullable: false,
                defaultValue: new Guid[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedAt",
                schema: "games",
                table: "TreasureHuntAttempts");

            migrationBuilder.DropColumn(
                name: "DiscoveredPointIds",
                schema: "games",
                table: "TreasureHuntAttempts");
        }
    }
}
