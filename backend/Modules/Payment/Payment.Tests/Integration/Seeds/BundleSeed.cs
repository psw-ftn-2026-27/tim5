using Payment.Domain.Bundles;
using Payment.Domain.Products;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class BundleSeed
{
    public static readonly Bundle DraftBundleOfExplorer = new(
        WellKnownUsers.Explorer,
        "Novosadske tvrdjave i hramovi",
        new Price(300),
        [
            new BundleProduct(ProductSeed.PaidTour.EntityId, ProductSeed.PaidTour.OwnerId, ProductSeed.PaidTour.Price),
            new BundleProduct(ProductSeed.SecondPaidTour.EntityId, ProductSeed.SecondPaidTour.OwnerId, ProductSeed.SecondPaidTour.Price)
        ]);

    public static Bundle[] All => [DraftBundleOfExplorer];
}
