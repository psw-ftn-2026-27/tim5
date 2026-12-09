using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.PurchasedBundles;

namespace Payment.Infrastructure.Persistence.PurchasedBundles;

internal static class PurchasedBundleConfiguration
{
    public static void ConfigurePurchasedBundles(this ModelBuilder modelBuilder)
    {
        ConfigurePurchasedBundle(modelBuilder.Entity<PurchasedBundle>());
    }

    private static void ConfigurePurchasedBundle(EntityTypeBuilder<PurchasedBundle> builder)
    {
        builder.HasIndex(purchasedBundle => purchasedBundle.TouristId);
    }
}
