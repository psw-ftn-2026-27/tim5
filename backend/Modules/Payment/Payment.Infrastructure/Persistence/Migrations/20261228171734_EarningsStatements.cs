using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EarningsStatements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EarningEntries",
                schema: "payment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    FullPrice = table.Column<int>(type: "integer", nullable: false),
                    PaidPrice = table.Column<int>(type: "integer", nullable: false),
                    DiscountId = table.Column<Guid>(type: "uuid", nullable: true),
                    CouponId = table.Column<Guid>(type: "uuid", nullable: true),
                    BundleId = table.Column<Guid>(type: "uuid", nullable: true),
                    AuthorShare = table.Column<int>(type: "integer", nullable: false),
                    PlatformShare = table.Column<int>(type: "integer", nullable: false),
                    PurchasedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Commission = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EarningEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EarningsStatements",
                schema: "payment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    EntryIds = table.Column<Guid[]>(type: "uuid[]", nullable: false),
                    Total = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    RejectionReason = table.Column<string>(type: "text", nullable: true),
                    Month = table.Column<int>(type: "integer", nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EarningsStatements", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EarningEntries_PurchasedAt",
                schema: "payment",
                table: "EarningEntries",
                column: "PurchasedAt");

            migrationBuilder.CreateIndex(
                name: "IX_EarningsStatements_AuthorId",
                schema: "payment",
                table: "EarningsStatements",
                column: "AuthorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EarningEntries",
                schema: "payment");

            migrationBuilder.DropTable(
                name: "EarningsStatements",
                schema: "payment");
        }
    }
}
