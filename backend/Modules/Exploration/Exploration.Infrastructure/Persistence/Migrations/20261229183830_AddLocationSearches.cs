using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Exploration.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLocationSearches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LocationSearches",
                schema: "exploration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExplorerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Area_Center_Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Area_Center_Longitude = table.Column<double>(type: "double precision", nullable: false),
                    Area_RadiusInKm = table.Column<double>(type: "double precision", nullable: false),
                    SearchedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Difficulties = table.Column<string[]>(type: "text[]", nullable: false),
                    Tags = table.Column<List<string>>(type: "text[]", nullable: false),
                    PriceRange_Min = table.Column<int>(type: "integer", nullable: true),
                    PriceRange_Max = table.Column<int>(type: "integer", nullable: true),
                    ResultCount = table.Column<int>(type: "integer", nullable: false),
                    UsedTitle = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationSearches", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LocationSearches_ExplorerId",
                schema: "exploration",
                table: "LocationSearches",
                column: "ExplorerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocationSearches",
                schema: "exploration");
        }
    }
}
