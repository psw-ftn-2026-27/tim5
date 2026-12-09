using Exploration.Domain.TourReviews;
using Identity.Tests.Integration.Seeds;

namespace Exploration.Tests.Integration.Seeds;

internal static class TourReviewSeed
{
    public static readonly TourReview OldTownReviewedByReviewerWithReview = new(
        TourSeed.PublishedOldTown.Id,
        TourPurchaseSeed.OldTownBoughtByReviewerWithReview.TouristId,
        new Rating(3),
        "Lepa šetnja, ali prekratka.",
        [UploadedImageSeed.ReviewerWithReviewsLinkedPortaPhoto.Id],
        50m,
        new DateTime(2026, 11, 16, 18, 0, 0, DateTimeKind.Utc));

    // The monasteries' reviewers are Identity's seeded users, so their usernames can be read back.
    public static readonly TourReview OlderTopRatedMonasteriesReviewBySecondExplorer = new(
        TourSeed.PublishedMonasteries.Id,
        UserSeed.SecondExplorer.Id,
        new Rating(5),
        "Krušedol je nezaboravan.",
        [],
        100m,
        new DateTime(2026, 11, 10, 9, 0, 0, DateTimeKind.Utc));

    public static readonly TourReview NewerLowRatedMonasteriesReviewByExplorerWithDeposit = new(
        TourSeed.PublishedMonasteries.Id,
        UserSeed.ExplorerWithDeposit.Id,
        new Rating(2),
        "Previše vožnje između manastira.",
        [],
        50m,
        new DateTime(2026, 11, 20, 9, 0, 0, DateTimeKind.Utc));

    public static readonly TourReview ArchivedSalasiReviewedByBuyerWithPosition = new(
        TourSeed.ArchivedSalasi.Id,
        TourPurchaseSeed.ArchivedSalasiBoughtByBuyerWithPosition.TouristId,
        new Rating(4),
        "Domaća kuhinja na salašu je odlična.",
        [],
        100m,
        new DateTime(2026, 11, 18, 12, 0, 0, DateTimeKind.Utc));

    public static TourReview[] All =>
        [OldTownReviewedByReviewerWithReview, OlderTopRatedMonasteriesReviewBySecondExplorer,
            NewerLowRatedMonasteriesReviewByExplorerWithDeposit, ArchivedSalasiReviewedByBuyerWithPosition];
}
