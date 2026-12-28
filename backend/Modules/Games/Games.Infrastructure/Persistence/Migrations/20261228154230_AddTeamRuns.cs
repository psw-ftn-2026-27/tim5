using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamRuns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsExcluded",
                schema: "games",
                table: "RaceTeams",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "TeamRuns",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RaceId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    HuntId = table.Column<Guid>(type: "uuid", nullable: false),
                    MemberIds = table.Column<Guid[]>(type: "uuid[]", nullable: false),
                    SolvedChallengeCount = table.Column<int>(type: "integer", nullable: false),
                    AreaRadius = table.Column<double>(type: "double precision", nullable: true),
                    DiscoveredPointIds = table.Column<Guid[]>(type: "uuid[]", nullable: false),
                    ArrivedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Place = table.Column<int>(type: "integer", nullable: true),
                    Badge_HuntName = table.Column<string>(type: "text", nullable: true),
                    Badge_Place = table.Column<int>(type: "integer", nullable: true),
                    Badge_AwardedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Steps = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamRuns", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeamRuns_RaceId",
                schema: "games",
                table: "TeamRuns",
                column: "RaceId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamRuns_TeamId",
                schema: "games",
                table: "TeamRuns",
                column: "TeamId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeamRuns",
                schema: "games");

            migrationBuilder.DropColumn(
                name: "IsExcluded",
                schema: "games",
                table: "RaceTeams");
        }
    }
}
