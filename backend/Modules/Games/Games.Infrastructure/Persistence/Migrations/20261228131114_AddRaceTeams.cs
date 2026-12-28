using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRaceTeams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RaceTeams",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    CaptainId = table.Column<Guid>(type: "uuid", nullable: false),
                    HuntRaceId = table.Column<Guid>(type: "uuid", nullable: false),
                    Members = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaceTeams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaceTeams_HuntRaces_HuntRaceId",
                        column: x => x.HuntRaceId,
                        principalSchema: "games",
                        principalTable: "HuntRaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RaceTeams_Code",
                schema: "games",
                table: "RaceTeams",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RaceTeams_HuntRaceId",
                schema: "games",
                table: "RaceTeams",
                column: "HuntRaceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RaceTeams",
                schema: "games");
        }
    }
}
