using Exploration.Tests.Integration.Seeds;
using Payment.Domain.Bundles;
using Payment.Domain.Products;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

// The products are snapshots taken when the bundle was saved, so this seed does not read ProductSeed,
// which itself refers to the published bundles here.
internal static class BundleSeed
{
    public static readonly Bundle DraftBundleOfExplorer = new(
        WellKnownUsers.Explorer,
        "Novosadske tvrdjave i hramovi",
        new Price(300),
        [
            new BundleProduct(TourSeed.PublishedVineyards.Id, WellKnownUsers.Explorer, new Price(150), false, false),
            new BundleProduct(TourSeed.PublishedMonasteries.Id, WellKnownUsers.Explorer, new Price(200), false, false)
        ]);

    public static readonly Bundle DraftBundleWithOneProduct = new(
        WellKnownUsers.Explorer,
        "Samo tvrdjava",
        new Price(100),
        [
            new BundleProduct(TourSeed.PublishedVineyards.Id, WellKnownUsers.Explorer, new Price(150), false, false)
        ]);

    public static readonly Bundle PublishedBundleOfExplorer = new(
        WellKnownUsers.Explorer,
        "Tvrdjava i sinagoga",
        new Price(300),
        [
            new BundleProduct(TourSeed.PublishedVineyards.Id, WellKnownUsers.Explorer, new Price(150), false, false),
            new BundleProduct(TourSeed.PublishedMonasteries.Id, WellKnownUsers.Explorer, new Price(200), false, false)
        ]);

    public static readonly Bundle PublishedBundleNoLongerBelowCurrentSum = new(
        WellKnownUsers.Explorer,
        "Tvrdjava i sinagoga pre pojeftinjenja",
        new Price(400),
        [
            new BundleProduct(TourSeed.PublishedVineyards.Id, WellKnownUsers.Explorer, new Price(200), false, false),
            new BundleProduct(TourSeed.PublishedMonasteries.Id, WellKnownUsers.Explorer, new Price(250), false, false)
        ]);

    static BundleSeed()
    {
        PublishedBundleOfExplorer.Publish(
            WellKnownUsers.Explorer,
            [
                new BundleProduct(TourSeed.PublishedVineyards.Id, WellKnownUsers.Explorer, new Price(150), false, false),
                new BundleProduct(TourSeed.PublishedMonasteries.Id, WellKnownUsers.Explorer, new Price(200), false, false)
            ]);
        PublishedBundleNoLongerBelowCurrentSum.Publish(
            WellKnownUsers.Explorer,
            [
                new BundleProduct(TourSeed.PublishedVineyards.Id, WellKnownUsers.Explorer, new Price(200), false, false),
                new BundleProduct(TourSeed.PublishedMonasteries.Id, WellKnownUsers.Explorer, new Price(250), false, false)
            ]);
    }

    public static Bundle[] All => [DraftBundleOfExplorer, DraftBundleWithOneProduct, PublishedBundleOfExplorer, PublishedBundleNoLongerBelowCurrentSum];
}
