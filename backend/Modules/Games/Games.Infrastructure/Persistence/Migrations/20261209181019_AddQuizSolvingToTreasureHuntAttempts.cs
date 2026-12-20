using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddQuizSolvingToTreasureHuntAttempts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "AreaRadius",
                schema: "games",
                table: "TreasureHuntAttempts",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SolvedChallengeCount",
                schema: "games",
                table: "TreasureHuntAttempts",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AreaRadius",
                schema: "games",
                table: "TreasureHuntAttempts");

            migrationBuilder.DropColumn(
                name: "SolvedChallengeCount",
                schema: "games",
                table: "TreasureHuntAttempts");
        }
    }
}
