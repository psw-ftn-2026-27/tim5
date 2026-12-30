using Exploration.Tests.Integration.Seeds;
using Games.Tests.Integration.Seeds;
using Payment.Domain.PurchaseTokens;

namespace Payment.Tests.Integration.Seeds;

internal static class PurchaseTokenSeed
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);
    private static readonly TimeOnly Noon = new(12, 0);

    public static readonly PurchaseToken PaidTourPurchasedByTouristWithoutCart = new(
        Guid.Parse("00000000-0000-0000-0007-000000000001"),
        ProductSeed.PaidTour.EntityId,
        new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken PaidTourPurchasedFirstByTouristWithTwoPurchases = new(
        WalletSeed.WalletWithTwoPurchases.TouristId,
        ProductSeed.PaidTour.EntityId,
        new DateTime(2026, 11, 10, 9, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken SecondPaidTourPurchasedLaterByTouristWithTwoPurchases = new(
        WalletSeed.WalletWithTwoPurchases.TouristId,
        ProductSeed.SecondPaidTour.EntityId,
        new DateTime(2026, 11, 12, 9, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken PaidTourPurchasedByAnotherTourist = new(
        WalletSeed.AnotherTouristsWalletWithOnePurchase.TouristId,
        ProductSeed.PaidTour.EntityId,
        new DateTime(2026, 11, 11, 9, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken ZeroCostTourPurchasedWithoutWalletTransaction = new(
        Guid.Parse("00000000-0000-0000-0005-000000000098"),
        ProductSeed.SecondPaidTour.EntityId,
        new DateTime(2026, 11, 13, 9, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken PaidTourOwnedByBundleBuyer = new(
        WalletSeed.WalletOfBundleBuyerOwningOneBundleProduct.TouristId,
        ProductSeed.PaidTour.EntityId,
        new DateTime(2026, 11, 14, 9, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken LongListedTourPurchasedBeforeThePeriodBeforeTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000011"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-41).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly PurchaseToken LongListedTourPurchasedEarlyInThePeriodBeforeTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000012"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-38).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly PurchaseToken LongListedTourPurchasedTheDayBeforeTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000013"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-31).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly PurchaseToken LongListedTourPurchasedOnTheFirstDayOfTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000014"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-30).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly PurchaseToken LongListedTourPurchasedDuringTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000015"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-25).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly PurchaseToken LongListedTourPurchasedOnTheLastDayOfTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000016"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-21).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly PurchaseToken LongListedTourPurchasedTheDayAfterTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000017"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-20).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly PurchaseToken ShortlyListedTourPurchasedOnItsListingDay = new(
        Guid.Parse("00000000-0000-0000-0007-000000000018"),
        ProductSeed.TourListedShortlyBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-35).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly PurchaseToken ShortlyListedTourPurchasedDuringTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000019"),
        ProductSeed.TourListedShortlyBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-22).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly PurchaseToken ShortlyListedTourPurchasedAfterTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000020"),
        ProductSeed.TourListedShortlyBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-5).ToDateTime(Noon, DateTimeKind.Utc));

    // Unlocked by the bundle the tourist bought, so this tourist bought these products only through the bundle.
    public static readonly PurchaseToken PaidTourUnlockedByBundleForTouristWhoStartedSecondPaidTour = new(
        TourExecutionSeed.RecentMonasteriesOfTouristWhoFinished.TouristId,
        ProductSeed.PaidTour.EntityId,
        new DateTime(2026, 11, 21, 9, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken SecondPaidTourUnlockedByBundleForTouristWhoStartedIt = new(
        TourExecutionSeed.RecentMonasteriesOfTouristWhoFinished.TouristId,
        ProductSeed.SecondPaidTour.EntityId,
        new DateTime(2026, 11, 21, 9, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken GalleriesHuntPurchasedByPlayerWhoCompletedIt = new(
        TreasureHuntAttemptSeed.PlayerWithACompletedGalleriesAttempt.UserId,
        ProductSeed.GalleriesHuntOfExplorer.EntityId,
        new DateTime(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken GalleriesHuntPurchasedByPlayerInItsLastChallenge = new(
        TreasureHuntAttemptSeed.TouristOnFortressWithAGalleriesAttemptInItsLastChallenge.UserId,
        ProductSeed.GalleriesHuntOfExplorer.EntityId,
        new DateTime(2026, 11, 22, 10, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken GalleriesHuntPurchasedByTouristWhoNeverStartedIt = new(
        Guid.Parse("00000000-0000-0000-0007-000000000021"),
        ProductSeed.GalleriesHuntOfExplorer.EntityId,
        new DateTime(2026, 11, 22, 11, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken OtherOwnersTourPurchasedByTourist = new(
        Guid.Parse("00000000-0000-0000-0007-000000000022"),
        ProductSeed.OtherOwnersTour.EntityId,
        new DateTime(2026, 11, 23, 9, 0, 0, DateTimeKind.Utc));

    public static PurchaseToken[] All =>
        [PaidTourPurchasedByTouristWithoutCart, PaidTourPurchasedFirstByTouristWithTwoPurchases,
            SecondPaidTourPurchasedLaterByTouristWithTwoPurchases, PaidTourPurchasedByAnotherTourist,
            ZeroCostTourPurchasedWithoutWalletTransaction,
            LongListedTourPurchasedBeforeThePeriodBeforeTheEndedDiscount, LongListedTourPurchasedEarlyInThePeriodBeforeTheEndedDiscount, LongListedTourPurchasedTheDayBeforeTheEndedDiscount,
            LongListedTourPurchasedOnTheFirstDayOfTheEndedDiscount, LongListedTourPurchasedDuringTheEndedDiscount, LongListedTourPurchasedOnTheLastDayOfTheEndedDiscount, LongListedTourPurchasedTheDayAfterTheEndedDiscount,
            ShortlyListedTourPurchasedOnItsListingDay, ShortlyListedTourPurchasedDuringTheEndedDiscount, ShortlyListedTourPurchasedAfterTheEndedDiscount, PaidTourOwnedByBundleBuyer,
            PaidTourUnlockedByBundleForTouristWhoStartedSecondPaidTour, SecondPaidTourUnlockedByBundleForTouristWhoStartedIt,
            GalleriesHuntPurchasedByPlayerWhoCompletedIt, GalleriesHuntPurchasedByPlayerInItsLastChallenge,
            GalleriesHuntPurchasedByTouristWhoNeverStartedIt, OtherOwnersTourPurchasedByTourist];
}
