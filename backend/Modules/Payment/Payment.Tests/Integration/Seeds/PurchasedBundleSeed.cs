using Exploration.Tests.Integration.Seeds;
using Payment.Domain.PurchasedBundles;

namespace Payment.Tests.Integration.Seeds;

internal static class PurchasedBundleSeed
{
    public static readonly PurchasedBundle PublishedBundlePurchasedByTourist = new(
        Guid.Parse("00000000-0000-0000-0010-000000000001"),
        BundleSeed.PublishedBundleOfExplorer.Id,
        BundleSeed.PublishedBundleOfExplorer.Price.Value,
        new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));

    // The products it unlocked are in PurchaseTokenSeed.
    public static readonly PurchasedBundle PublishedBundlePurchasedByTouristWhoStartedSecondPaidTour = new(
        TourExecutionSeed.RecentMonasteriesOfTouristWhoFinished.TouristId,
        BundleSeed.PublishedBundleOfExplorer.Id,
        BundleSeed.PublishedBundleOfExplorer.Price.Value,
        new DateTime(2026, 11, 21, 9, 0, 0, DateTimeKind.Utc));

    public static PurchasedBundle[] All => [PublishedBundlePurchasedByTourist, PublishedBundlePurchasedByTouristWhoStartedSecondPaidTour];
}
