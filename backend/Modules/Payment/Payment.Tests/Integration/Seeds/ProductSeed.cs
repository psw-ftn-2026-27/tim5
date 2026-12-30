using Exploration.Tests.Integration.Seeds;
using Games.Tests.Integration.Seeds;
using Payment.Domain.Products;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class ProductSeed
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);
    private static readonly DateOnly ListedLongAgo = Today.AddDays(-90);

    public static readonly Product PaidTour = new(
        TourSeed.PublishedVineyards.Id, "Petrovaradinska tvrdjava", WellKnownUsers.Explorer, new Price(150), ListedLongAgo);

    public static readonly Product FreeTour = new(
        Guid.Parse("00000000-0000-0000-0004-000000000002"), "Dunavski kej", WellKnownUsers.Explorer, new Price(0), ListedLongAgo);

    public static readonly Product SecondPaidTour = new(
        TourSeed.PublishedMonasteries.Id, "Novosadska sinagoga", WellKnownUsers.Explorer, new Price(200), ListedLongAgo);

    public static readonly Product ArchivedPaidTour = new(
        TourSeed.ArchivedSalasi.Id, "Backi salasi", WellKnownUsers.Explorer, new Price(120), ListedLongAgo);

    public static readonly Product OtherOwnersTour = new(
        Guid.Parse("00000000-0000-0000-0004-000000000005"), "Sremski Karlovci", WellKnownUsers.SecondExplorer, new Price(180), ListedLongAgo);

    public static readonly Product PublishedFreeTour = new(
        TourSeed.PublishedOldTown.Id, "Stari grad Novog Sada", WellKnownUsers.SecondExplorer, new Price(0), ListedLongAgo);

    public static readonly Product PaidPublishedHunt = new(
        TreasureHuntSeed.PublishedCityCenterHunt.Id, "Blago centra", WellKnownUsers.Administrator, new Price(90), ListedLongAgo);

    public static readonly Product PaidDraftHunt = new(
        TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id, "Blago Dunava", WellKnownUsers.Administrator, new Price(70), ListedLongAgo);

    public static readonly Product TourListedLongBeforeEndedDiscountWithSales = new(
        Guid.Parse("00000000-0000-0000-0004-000000000006"), "Kamenicki park", WellKnownUsers.Explorer, new Price(140), ListedLongAgo);

    public static readonly Product TourListedShortlyBeforeEndedDiscountWithSales = new(
        Guid.Parse("00000000-0000-0000-0004-000000000007"), "Ribarsko ostrvo", WellKnownUsers.Explorer, new Price(160), Today.AddDays(-35));

    public static readonly Product PublishedBundleOfExplorer = new(
        BundleSeed.PublishedBundleOfExplorer.Id, BundleSeed.PublishedBundleOfExplorer.Name, WellKnownUsers.Explorer, BundleSeed.PublishedBundleOfExplorer.Price, ListedLongAgo);

    public static readonly Product PublishedBundleNoLongerBelowCurrentSum = new(
        BundleSeed.PublishedBundleNoLongerBelowCurrentSum.Id, BundleSeed.PublishedBundleNoLongerBelowCurrentSum.Name, WellKnownUsers.Explorer, BundleSeed.PublishedBundleNoLongerBelowCurrentSum.Price, ListedLongAgo);

    public static readonly Product PublishedBundleWithDraftHunt = new(
        BundleSeed.PublishedBundleWithDraftHunt.Id, BundleSeed.PublishedBundleWithDraftHunt.Name, WellKnownUsers.Administrator, BundleSeed.PublishedBundleWithDraftHunt.Price, ListedLongAgo);

    public static readonly Product PublishedBundleWithArchivedTour = new(
        BundleSeed.PublishedBundleWithArchivedTour.Id, BundleSeed.PublishedBundleWithArchivedTour.Name, WellKnownUsers.Explorer, BundleSeed.PublishedBundleWithArchivedTour.Price, ListedLongAgo);

    public static readonly Product TourWithDiscountEndedEarly = new(
        Guid.Parse("00000000-0000-0000-0004-000000000008"), "Futoski park", WellKnownUsers.Explorer, new Price(110), ListedLongAgo);

    public static readonly Product GalleriesHuntOfExplorer = new(
        TreasureHuntSeed.PublishedGalleriesHunt.Id, "Blago galerija", WellKnownUsers.Explorer, new Price(80), ListedLongAgo);

    public static Product[] All =>
        [PaidTour, FreeTour, SecondPaidTour, ArchivedPaidTour, OtherOwnersTour, PublishedFreeTour, PaidPublishedHunt, PaidDraftHunt,
            TourListedLongBeforeEndedDiscountWithSales, TourListedShortlyBeforeEndedDiscountWithSales, TourWithDiscountEndedEarly, GalleriesHuntOfExplorer,
            PublishedBundleOfExplorer, PublishedBundleNoLongerBelowCurrentSum, PublishedBundleWithDraftHunt, PublishedBundleWithArchivedTour];
}