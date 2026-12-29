using Exploration.Domain.Tours;

namespace Exploration.Tests.Integration.Seeds;

// The aggregate's name is qualified because, inside Exploration.Tests.Integration, the simple
// name TourExecution means the test folder's namespace.
internal static class TourExecutionSeed
{
    public static readonly Domain.TourExecutions.TourExecution ActiveOldTownOfTouristOnOldTown = new(
        TouristPositionSeed.TouristOnOldTownAtDanubePark.UserId,
        TourSeed.PublishedOldTown.Id,
        new Location(45.2551, 19.8451),
        new DateTime(2026, 11, 16, 9, 15, 0, DateTimeKind.Utc));

    public static readonly Domain.TourExecutions.TourExecution ActiveFortressWithClockTowerCompletedOfTouristOnFortress;
    public static readonly Domain.TourExecutions.TourExecution AbandonedFortressWithClockTowerCompletedOfBuyerWhoAbandoned;
    public static readonly Domain.TourExecutions.TourExecution CompletedFortressOfTouristWhoFinished;
    public static readonly Domain.TourExecutions.TourExecution AbandonedOldTownOfTouristWhoFinished;

    // Reviewing depends on how recent the last activity is, so these two executions are seeded relative to now.
    public static readonly Domain.TourExecutions.TourExecution RecentHalfOfOldTownOfReviewerWithoutReview;
    public static readonly Domain.TourExecutions.TourExecution RecentHalfOfOldTownOfReviewerWithReview;

    // An active execution counts as active only within a day of its last activity, and continuing
    // depends on how recent the last activity is, so these executions are seeded relative to now.
    public static readonly Domain.TourExecutions.TourExecution RecentOldTownOfTouristOnRecentOldTown;
    public static readonly Domain.TourExecutions.TourExecution RecentFortressWithClockTowerCompletedOfTouristOnRecentFortress;
    public static readonly Domain.TourExecutions.TourExecution AbandonedTwoDaysAgoOldTownWithLibertySquareCompletedOfOldTownAbandoner;
    public static readonly Domain.TourExecutions.TourExecution AbandonedTwoDaysAgoOldTownOfOldTownAbandonerWithoutPosition;
    public static readonly Domain.TourExecutions.TourExecution AbandonedTenDaysAgoOldTownOfLongAgoOldTownAbandoner;
    public static readonly Domain.TourExecutions.TourExecution ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused;
    public static readonly Domain.TourExecutions.TourExecution RecentMonasteriesOfTouristWhoFinished;

    static TourExecutionSeed()
    {
        RecentOldTownOfTouristOnRecentOldTown = new(
            TouristPositionSeed.TouristOnRecentOldTownAtDanubePark.UserId,
            TourSeed.PublishedOldTown.Id,
            new Location(45.2551, 19.8451),
            DateTime.UtcNow.AddHours(-1));

        RecentFortressWithClockTowerCompletedOfTouristOnRecentFortress = new(
            TouristPositionSeed.TouristOnRecentFortressAtGalleries.UserId,
            TourSeed.PublishedFortressWithSecrets.Id,
            new Location(45.2517, 19.8620),
            DateTime.UtcNow.AddHours(-2));
        RecentFortressWithClockTowerCompletedOfTouristOnRecentFortress.RecordPosition(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[0].Location,
            DateTime.UtcNow.AddHours(-1));
        RecentFortressWithClockTowerCompletedOfTouristOnRecentFortress.CompleteKeyPoint(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[0].Id,
            DateTime.UtcNow.AddHours(-1),
            false,
            TourSeed.PublishedFortressWithSecrets.KeyPoints.Count);

        AbandonedTwoDaysAgoOldTownWithLibertySquareCompletedOfOldTownAbandoner = new(
            TouristPositionSeed.OldTownAbandonerAtLibertySquare.UserId,
            TourSeed.PublishedOldTown.Id,
            new Location(45.2545, 19.8440),
            DateTime.UtcNow.AddDays(-2));
        AbandonedTwoDaysAgoOldTownWithLibertySquareCompletedOfOldTownAbandoner.RecordPosition(
            TourSeed.PublishedOldTown.KeyPoints[0].Location,
            DateTime.UtcNow.AddDays(-2).AddMinutes(10));
        AbandonedTwoDaysAgoOldTownWithLibertySquareCompletedOfOldTownAbandoner.CompleteKeyPoint(
            TourSeed.PublishedOldTown.KeyPoints[0].Id,
            DateTime.UtcNow.AddDays(-2).AddMinutes(10),
            false,
            TourSeed.PublishedOldTown.KeyPoints.Count);
        AbandonedTwoDaysAgoOldTownWithLibertySquareCompletedOfOldTownAbandoner.Abandon();

        AbandonedTwoDaysAgoOldTownOfOldTownAbandonerWithoutPosition = new(
            TourPurchaseSeed.OldTownBoughtByOldTownAbandonerWithoutPosition.TouristId,
            TourSeed.PublishedOldTown.Id,
            new Location(45.2545, 19.8440),
            DateTime.UtcNow.AddDays(-2));
        AbandonedTwoDaysAgoOldTownOfOldTownAbandonerWithoutPosition.Abandon();

        AbandonedTenDaysAgoOldTownOfLongAgoOldTownAbandoner = new(
            TouristPositionSeed.LongAgoOldTownAbandonerAtLibertySquare.UserId,
            TourSeed.PublishedOldTown.Id,
            new Location(45.2545, 19.8440),
            DateTime.UtcNow.AddDays(-10));
        AbandonedTenDaysAgoOldTownOfLongAgoOldTownAbandoner.RecordPosition(
            new Location(45.2548, 19.8445),
            DateTime.UtcNow.AddDays(-10).AddMinutes(10));
        AbandonedTenDaysAgoOldTownOfLongAgoOldTownAbandoner.Abandon();

        ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused = new(
            Guid.Parse("00000000-0000-0000-0008-000000000015"),
            TourSeed.PublishedOldTown.Id,
            new Location(45.2545, 19.8440),
            DateTime.UtcNow.AddDays(-3));
        ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused.RecordPosition(
            TourSeed.PublishedOldTown.KeyPoints[0].Location,
            DateTime.UtcNow.AddDays(-3).AddMinutes(10));
        ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused.CompleteKeyPoint(
            TourSeed.PublishedOldTown.KeyPoints[0].Id,
            DateTime.UtcNow.AddDays(-3).AddMinutes(10),
            false,
            TourSeed.PublishedOldTown.KeyPoints.Count);
        ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused.Abandon();
        ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused.Resume(
            new Location(45.2549, 19.8470),
            DateTime.UtcNow.AddDays(-1));
        ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused.RecordPosition(
            new Location(45.2550, 19.8490),
            DateTime.UtcNow.AddDays(-1).AddMinutes(15));
        ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused.Abandon();

        ActiveFortressWithClockTowerCompletedOfTouristOnFortress = new(
            TouristPositionSeed.TouristOnFortressAtGalleries.UserId,
            TourSeed.PublishedFortressWithSecrets.Id,
            new Location(45.2517, 19.8620),
            new DateTime(2026, 11, 17, 9, 0, 0, DateTimeKind.Utc));
        ActiveFortressWithClockTowerCompletedOfTouristOnFortress.RecordPosition(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[0].Location,
            new DateTime(2026, 11, 17, 9, 1, 0, DateTimeKind.Utc));
        ActiveFortressWithClockTowerCompletedOfTouristOnFortress.CompleteKeyPoint(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[0].Id,
            new DateTime(2026, 11, 17, 9, 1, 0, DateTimeKind.Utc),
            false,
            TourSeed.PublishedFortressWithSecrets.KeyPoints.Count);

        AbandonedFortressWithClockTowerCompletedOfBuyerWhoAbandoned = new(
            TouristPositionSeed.FortressBuyerWhoAbandonedAtGalleries.UserId,
            TourSeed.PublishedFortressWithSecrets.Id,
            new Location(45.2517, 19.8620),
            new DateTime(2026, 11, 16, 13, 0, 0, DateTimeKind.Utc));
        AbandonedFortressWithClockTowerCompletedOfBuyerWhoAbandoned.RecordPosition(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[0].Location,
            new DateTime(2026, 11, 16, 13, 1, 0, DateTimeKind.Utc));
        AbandonedFortressWithClockTowerCompletedOfBuyerWhoAbandoned.CompleteKeyPoint(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[0].Id,
            new DateTime(2026, 11, 16, 13, 1, 0, DateTimeKind.Utc),
            false,
            TourSeed.PublishedFortressWithSecrets.KeyPoints.Count);
        AbandonedFortressWithClockTowerCompletedOfBuyerWhoAbandoned.RecordPosition(
            new Location(45.2524, 19.8628),
            new DateTime(2026, 11, 16, 13, 20, 0, DateTimeKind.Utc));
        AbandonedFortressWithClockTowerCompletedOfBuyerWhoAbandoned.Abandon();

        CompletedFortressOfTouristWhoFinished = new(
            Guid.Parse("00000000-0000-0000-0008-000000000008"),
            TourSeed.PublishedFortressWithSecrets.Id,
            new Location(45.2517, 19.8620),
            new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc));
        CompletedFortressOfTouristWhoFinished.RecordPosition(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[0].Location,
            new DateTime(2026, 11, 15, 10, 5, 0, DateTimeKind.Utc));
        CompletedFortressOfTouristWhoFinished.CompleteKeyPoint(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[0].Id,
            new DateTime(2026, 11, 15, 10, 5, 0, DateTimeKind.Utc),
            false,
            TourSeed.PublishedFortressWithSecrets.KeyPoints.Count);
        CompletedFortressOfTouristWhoFinished.RecordPosition(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[1].Location,
            new DateTime(2026, 11, 15, 10, 30, 0, DateTimeKind.Utc));
        CompletedFortressOfTouristWhoFinished.CompleteKeyPoint(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[1].Id,
            new DateTime(2026, 11, 15, 10, 30, 0, DateTimeKind.Utc),
            false,
            TourSeed.PublishedFortressWithSecrets.KeyPoints.Count);
        CompletedFortressOfTouristWhoFinished.RecordPosition(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[2].Location,
            new DateTime(2026, 11, 15, 11, 0, 0, DateTimeKind.Utc));
        CompletedFortressOfTouristWhoFinished.CompleteKeyPoint(
            TourSeed.PublishedFortressWithSecrets.KeyPoints[2].Id,
            new DateTime(2026, 11, 15, 11, 0, 0, DateTimeKind.Utc),
            true,
            TourSeed.PublishedFortressWithSecrets.KeyPoints.Count);

        // Started after the completed fortress execution of the same tourist, so it is the newer one.
        AbandonedOldTownOfTouristWhoFinished = new(
            CompletedFortressOfTouristWhoFinished.TouristId,
            TourSeed.PublishedOldTown.Id,
            new Location(45.2540, 19.8470),
            new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));
        AbandonedOldTownOfTouristWhoFinished.RecordPosition(
            new Location(45.2545, 19.8460),
            new DateTime(2026, 11, 20, 10, 10, 0, DateTimeKind.Utc));
        AbandonedOldTownOfTouristWhoFinished.Abandon();

        // Gives the tourist who finished an active execution beside the completed and the abandoned one.
        RecentMonasteriesOfTouristWhoFinished = new(
            CompletedFortressOfTouristWhoFinished.TouristId,
            TourSeed.PublishedMonasteries.Id,
            new Location(45.1190, 19.9410),
            DateTime.UtcNow.AddHours(-2));
        RecentMonasteriesOfTouristWhoFinished.RecordPosition(
            TourSeed.PublishedMonasteries.KeyPoints[0].Location,
            DateTime.UtcNow.AddHours(-1));

        RecentHalfOfOldTownOfReviewerWithoutReview = new(
            TourPurchaseSeed.OldTownBoughtByReviewerWithoutReview.TouristId,
            TourSeed.PublishedOldTown.Id,
            new Location(45.2551, 19.8451),
            DateTime.UtcNow.AddHours(-2));
        RecentHalfOfOldTownOfReviewerWithoutReview.RecordPosition(
            TourSeed.PublishedOldTown.KeyPoints[0].Location,
            DateTime.UtcNow.AddHours(-1));
        RecentHalfOfOldTownOfReviewerWithoutReview.CompleteKeyPoint(
            TourSeed.PublishedOldTown.KeyPoints[0].Id,
            DateTime.UtcNow.AddHours(-1),
            false,
            TourSeed.PublishedOldTown.KeyPoints.Count);

        RecentHalfOfOldTownOfReviewerWithReview = new(
            TourPurchaseSeed.OldTownBoughtByReviewerWithReview.TouristId,
            TourSeed.PublishedOldTown.Id,
            new Location(45.2551, 19.8451),
            DateTime.UtcNow.AddHours(-2));
        RecentHalfOfOldTownOfReviewerWithReview.RecordPosition(
            TourSeed.PublishedOldTown.KeyPoints[0].Location,
            DateTime.UtcNow.AddHours(-1));
        RecentHalfOfOldTownOfReviewerWithReview.CompleteKeyPoint(
            TourSeed.PublishedOldTown.KeyPoints[0].Id,
            DateTime.UtcNow.AddHours(-1),
            false,
            TourSeed.PublishedOldTown.KeyPoints.Count);
    }

    public static Domain.TourExecutions.TourExecution[] All =>
        [ActiveOldTownOfTouristOnOldTown, ActiveFortressWithClockTowerCompletedOfTouristOnFortress,
            AbandonedFortressWithClockTowerCompletedOfBuyerWhoAbandoned, CompletedFortressOfTouristWhoFinished,
            AbandonedOldTownOfTouristWhoFinished,
            RecentHalfOfOldTownOfReviewerWithoutReview,
            RecentHalfOfOldTownOfReviewerWithReview,
            RecentOldTownOfTouristOnRecentOldTown, RecentFortressWithClockTowerCompletedOfTouristOnRecentFortress,
            AbandonedTwoDaysAgoOldTownWithLibertySquareCompletedOfOldTownAbandoner,
            AbandonedTwoDaysAgoOldTownOfOldTownAbandonerWithoutPosition,
            AbandonedTenDaysAgoOldTownOfLongAgoOldTownAbandoner,
            ContinuedAndAbandonedAgainOldTownOfTouristWhoPaused,
            RecentMonasteriesOfTouristWhoFinished];
}
