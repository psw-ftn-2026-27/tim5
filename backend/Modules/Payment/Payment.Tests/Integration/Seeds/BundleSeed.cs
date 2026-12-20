using Exploration.Tests.Integration.Seeds;
using Games.Tests.Integration.Seeds;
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
            new BundleProduct(TourSeed.PublishedVineyards.Id, "Petrovaradinska tvrdjava", WellKnownUsers.Explorer, new Price(150), false, false),
            new BundleProduct(TourSeed.PublishedMonasteries.Id, "Novosadska sinagoga", WellKnownUsers.Explorer, new Price(200), false, false)
        ]);

    public static readonly Bundle DraftBundleWithOneProduct = new(
        WellKnownUsers.Explorer,
        "Samo tvrdjava",
        new Price(100),
        [
            new BundleProduct(TourSeed.PublishedVineyards.Id, "Petrovaradinska tvrdjava", WellKnownUsers.Explorer, new Price(150), false, false)
        ]);

    public static readonly Bundle PublishedBundleOfExplorer = new(
        WellKnownUsers.Explorer,
        "Tvrdjava i sinagoga",
        new Price(300),
        [
            new BundleProduct(TourSeed.PublishedVineyards.Id, "Petrovaradinska tvrdjava", WellKnownUsers.Explorer, new Price(150), false, false),
            new BundleProduct(TourSeed.PublishedMonasteries.Id, "Novosadska sinagoga", WellKnownUsers.Explorer, new Price(200), false, false)
        ]);

    public static readonly Bundle PublishedBundleNoLongerBelowCurrentSum = new(
        WellKnownUsers.Explorer,
        "Tvrdjava i sinagoga pre pojeftinjenja",
        new Price(400),
        [
            new BundleProduct(TourSeed.PublishedVineyards.Id, "Petrovaradinska tvrdjava", WellKnownUsers.Explorer, new Price(200), false, false),
            new BundleProduct(TourSeed.PublishedMonasteries.Id, "Novosadska sinagoga", WellKnownUsers.Explorer, new Price(250), false, false)
        ]);

    // Published while its hunt was published; the hunt has since gone back to a draft in Games.
    public static readonly Bundle PublishedBundleWithDraftHunt = new(
        WellKnownUsers.Administrator,
        "Blago grada i Dunava",
        new Price(120),
        [
            new BundleProduct(TreasureHuntSeed.PublishedCityCenterHunt.Id, "Blago centra", WellKnownUsers.Administrator, new Price(90), false, false),
            new BundleProduct(TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id, "Blago Dunava", WellKnownUsers.Administrator, new Price(70), false, false)
        ]);

    // Published while its tour was published; the tour has since been archived in Exploration.
    public static readonly Bundle PublishedBundleWithArchivedTour = new(
        WellKnownUsers.Explorer,
        "Tvrdjava i salasi",
        new Price(200),
        [
            new BundleProduct(TourSeed.PublishedVineyards.Id, "Petrovaradinska tvrdjava", WellKnownUsers.Explorer, new Price(150), false, false),
            new BundleProduct(TourSeed.ArchivedSalasi.Id, "Backi salasi", WellKnownUsers.Explorer, new Price(120), false, false)
        ]);

    static BundleSeed()
    {
        PublishedBundleOfExplorer.Publish(
            WellKnownUsers.Explorer,
            [
                new BundleProduct(TourSeed.PublishedVineyards.Id, "Petrovaradinska tvrdjava", WellKnownUsers.Explorer, new Price(150), false, false),
                new BundleProduct(TourSeed.PublishedMonasteries.Id, "Novosadska sinagoga", WellKnownUsers.Explorer, new Price(200), false, false)
            ]);
        PublishedBundleNoLongerBelowCurrentSum.Publish(
            WellKnownUsers.Explorer,
            [
                new BundleProduct(TourSeed.PublishedVineyards.Id, "Petrovaradinska tvrdjava", WellKnownUsers.Explorer, new Price(200), false, false),
                new BundleProduct(TourSeed.PublishedMonasteries.Id, "Novosadska sinagoga", WellKnownUsers.Explorer, new Price(250), false, false)
            ]);
        PublishedBundleWithDraftHunt.Publish(
            WellKnownUsers.Administrator,
            [
                new BundleProduct(TreasureHuntSeed.PublishedCityCenterHunt.Id, "Blago centra", WellKnownUsers.Administrator, new Price(90), false, false),
                new BundleProduct(TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id, "Blago Dunava", WellKnownUsers.Administrator, new Price(70), false, false)
            ]);
        PublishedBundleWithArchivedTour.Publish(
            WellKnownUsers.Explorer,
            [
                new BundleProduct(TourSeed.PublishedVineyards.Id, "Petrovaradinska tvrdjava", WellKnownUsers.Explorer, new Price(150), false, false),
                new BundleProduct(TourSeed.ArchivedSalasi.Id, "Backi salasi", WellKnownUsers.Explorer, new Price(120), false, false)
            ]);
    }

    public static Bundle[] All => [DraftBundleOfExplorer, DraftBundleWithOneProduct, PublishedBundleOfExplorer, PublishedBundleNoLongerBelowCurrentSum,
        PublishedBundleWithDraftHunt, PublishedBundleWithArchivedTour];
}
