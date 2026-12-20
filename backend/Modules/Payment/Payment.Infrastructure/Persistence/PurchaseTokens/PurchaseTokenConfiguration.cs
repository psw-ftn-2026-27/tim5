using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.PurchaseTokens;

namespace Payment.Infrastructure.Persistence.PurchaseTokens;

internal static class PurchaseTokenConfiguration
{
    public static void ConfigurePurchaseTokens(this ModelBuilder modelBuilder)
    {
        ConfigurePurchaseToken(modelBuilder.Entity<PurchaseToken>());
    }

    private static void ConfigurePurchaseToken(EntityTypeBuilder<PurchaseToken> builder)
    {
        // The table keeps its name from before the rename to PurchaseToken, so the rename
        // does not drop and recreate it with every purchase token in it.
        builder.ToTable("TourPurchaseTokens");
        builder.HasIndex(token => new { token.TouristId, token.EntityId }).IsUnique();
    }
}
