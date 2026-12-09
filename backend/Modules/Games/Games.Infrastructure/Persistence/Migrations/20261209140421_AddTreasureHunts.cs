using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTreasureHunts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TreasureHunts",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Xp = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreasureHunts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HuntLocationChallenges",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    OrderNumber = table.Column<int>(type: "integer", nullable: false),
                    StartLocation_Latitude = table.Column<double>(type: "double precision", nullable: false),
                    StartLocation_Longitude = table.Column<double>(type: "double precision", nullable: false),
                    TreasureHuntId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HuntLocationChallenges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HuntLocationChallenges_TreasureHunts_TreasureHuntId",
                        column: x => x.TreasureHuntId,
                        principalSchema: "games",
                        principalTable: "TreasureHunts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HuntQuizzes",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Instructions = table.Column<string>(type: "text", nullable: false),
                    Location_Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Location_Longitude = table.Column<double>(type: "double precision", nullable: false),
                    TreasureHuntId = table.Column<Guid>(type: "uuid", nullable: false),
                    Questions = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HuntQuizzes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HuntQuizzes_TreasureHunts_TreasureHuntId",
                        column: x => x.TreasureHuntId,
                        principalSchema: "games",
                        principalTable: "TreasureHunts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HuntHiddenPoints",
                schema: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ImageId = table.Column<Guid>(type: "uuid", nullable: false),
                    Location_Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Location_Longitude = table.Column<double>(type: "double precision", nullable: false),
                    HuntLocationChallengeId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HuntHiddenPoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HuntHiddenPoints_HuntLocationChallenges_HuntLocationChallen~",
                        column: x => x.HuntLocationChallengeId,
                        principalSchema: "games",
                        principalTable: "HuntLocationChallenges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HuntHiddenPoints_HuntLocationChallengeId",
                schema: "games",
                table: "HuntHiddenPoints",
                column: "HuntLocationChallengeId");

            migrationBuilder.CreateIndex(
                name: "IX_HuntLocationChallenges_TreasureHuntId",
                schema: "games",
                table: "HuntLocationChallenges",
                column: "TreasureHuntId");

            migrationBuilder.CreateIndex(
                name: "IX_HuntQuizzes_TreasureHuntId",
                schema: "games",
                table: "HuntQuizzes",
                column: "TreasureHuntId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HuntHiddenPoints",
                schema: "games");

            migrationBuilder.DropTable(
                name: "HuntQuizzes",
                schema: "games");

            migrationBuilder.DropTable(
                name: "HuntLocationChallenges",
                schema: "games");

            migrationBuilder.DropTable(
                name: "TreasureHunts",
                schema: "games");
        }
    }
}
