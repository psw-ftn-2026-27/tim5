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

    // The fortress's reviews spread over three months: two in November, one in December,
    // and one given in October and changed in December.
    public static readonly TourReview FortressReviewedInNovemberByTouristWhoFinished = new(
        TourSeed.PublishedFortressWithSecrets.Id,
        TourExecutionSeed.CompletedFortressOfTouristWhoFinished.TouristId,
        new Rating(5),
        "Priče o tvrđavi su odlične.",
        [],
        100m,
        new DateTime(2026, 11, 15, 12, 0, 0, DateTimeKind.Utc));

    public static readonly TourReview FortressReviewedInNovemberByTouristOnFortress = new(
        TourSeed.PublishedFortressWithSecrets.Id,
        TourExecutionSeed.ActiveFortressWithClockTowerCompletedOfTouristOnFortress.TouristId,
        new Rating(2),
        "Galerije su bile zatvorene.",
        [],
        50m,
        new DateTime(2026, 11, 17, 12, 0, 0, DateTimeKind.Utc));

    public static readonly TourReview FortressReviewedInDecember = new(
        TourSeed.PublishedFortressWithSecrets.Id,
        Guid.Parse("00000000-0000-0000-0008-000000000009"),
        new Rating(4),
        "Lep pogled sa Gornjeg platoa.",
        [],
        100m,
        new DateTime(2026, 12, 2, 10, 0, 0, DateTimeKind.Utc));

    public static readonly TourReview FortressReviewedInOctoberAndChangedInDecember;

    static TourReviewSeed()
    {
        FortressReviewedInOctoberAndChangedInDecember = new(
            TourSeed.PublishedFortressWithSecrets.Id,
            Guid.Parse("00000000-0000-0000-0008-000000000010"),
            new Rating(1),
            "Nisam našao ulaz u galerije.",
            [],
            50m,
            new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc));
        FortressReviewedInOctoberAndChangedInDecember.Change(
            new Rating(3),
            "Drugi put sam našao ulaz, tura je solidna.",
            [],
            new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc));
    }

    public static TourReview[] All =>
        [OldTownReviewedByReviewerWithReview, OlderTopRatedMonasteriesReviewBySecondExplorer,
            NewerLowRatedMonasteriesReviewByExplorerWithDeposit, ArchivedSalasiReviewedByBuyerWithPosition,
            FortressReviewedInNovemberByTouristWhoFinished, FortressReviewedInNovemberByTouristOnFortress,
            FortressReviewedInDecember, FortressReviewedInOctoberAndChangedInDecember];
}
