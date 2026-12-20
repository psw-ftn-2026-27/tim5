using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBadgesToTreasureHuntAttempts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Badge_AwardedAt",
                schema: "games",
                table: "TreasureHuntAttempts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Badge_Place",
                schema: "games",
                table: "TreasureHuntAttempts",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Badge_AwardedAt",
                schema: "games",
                table: "TreasureHuntAttempts");

            migrationBuilder.DropColumn(
                name: "Badge_Place",
                schema: "games",
                table: "TreasureHuntAttempts");
        }
    }
}
