using Payment.Domain.TourPurchaseTokens;

namespace Payment.Tests.Integration.Seeds;

internal static class TourPurchaseTokenSeed
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);
    private static readonly TimeOnly Noon = new(12, 0);

    public static readonly TourPurchaseToken PaidTourPurchasedByTouristWithoutCart = new(
        Guid.Parse("00000000-0000-0000-0007-000000000001"),
        ProductSeed.PaidTour.EntityId,
        new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc));

    public static readonly TourPurchaseToken PaidTourPurchasedFirstByTouristWithTwoPurchases = new(
        WalletSeed.WalletWithTwoPurchases.TouristId,
        ProductSeed.PaidTour.EntityId,
        new DateTime(2026, 11, 10, 9, 0, 0, DateTimeKind.Utc));

    public static readonly TourPurchaseToken SecondPaidTourPurchasedLaterByTouristWithTwoPurchases = new(
        WalletSeed.WalletWithTwoPurchases.TouristId,
        ProductSeed.SecondPaidTour.EntityId,
        new DateTime(2026, 11, 12, 9, 0, 0, DateTimeKind.Utc));

    public static readonly TourPurchaseToken PaidTourPurchasedByAnotherTourist = new(
        WalletSeed.AnotherTouristsWalletWithOnePurchase.TouristId,
        ProductSeed.PaidTour.EntityId,
        new DateTime(2026, 11, 11, 9, 0, 0, DateTimeKind.Utc));

    public static readonly TourPurchaseToken ZeroCostTourPurchasedWithoutWalletTransaction = new(
        Guid.Parse("00000000-0000-0000-0005-000000000098"),
        ProductSeed.SecondPaidTour.EntityId,
        new DateTime(2026, 11, 13, 9, 0, 0, DateTimeKind.Utc));

    public static readonly TourPurchaseToken LongListedTourPurchasedBeforeThePeriodBeforeTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000011"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-41).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly TourPurchaseToken LongListedTourPurchasedEarlyInThePeriodBeforeTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000012"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-38).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly TourPurchaseToken LongListedTourPurchasedTheDayBeforeTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000013"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-31).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly TourPurchaseToken LongListedTourPurchasedOnTheFirstDayOfTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000014"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-30).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly TourPurchaseToken LongListedTourPurchasedDuringTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000015"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-25).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly TourPurchaseToken LongListedTourPurchasedOnTheLastDayOfTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000016"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-21).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly TourPurchaseToken LongListedTourPurchasedTheDayAfterTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000017"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-20).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly TourPurchaseToken ShortlyListedTourPurchasedOnItsListingDay = new(
        Guid.Parse("00000000-0000-0000-0007-000000000018"),
        ProductSeed.TourListedShortlyBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-35).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly TourPurchaseToken ShortlyListedTourPurchasedDuringTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000019"),
        ProductSeed.TourListedShortlyBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-22).ToDateTime(Noon, DateTimeKind.Utc));

    public static readonly TourPurchaseToken ShortlyListedTourPurchasedAfterTheEndedDiscount = new(
        Guid.Parse("00000000-0000-0000-0007-000000000020"),
        ProductSeed.TourListedShortlyBeforeEndedDiscountWithSales.EntityId,
        Today.AddDays(-5).ToDateTime(Noon, DateTimeKind.Utc));

    public static TourPurchaseToken[] All =>
        [PaidTourPurchasedByTouristWithoutCart, PaidTourPurchasedFirstByTouristWithTwoPurchases,
            SecondPaidTourPurchasedLaterByTouristWithTwoPurchases, PaidTourPurchasedByAnotherTourist,
            ZeroCostTourPurchasedWithoutWalletTransaction,
            LongListedTourPurchasedBeforeThePeriodBeforeTheEndedDiscount, LongListedTourPurchasedEarlyInThePeriodBeforeTheEndedDiscount, LongListedTourPurchasedTheDayBeforeTheEndedDiscount,
            LongListedTourPurchasedOnTheFirstDayOfTheEndedDiscount, LongListedTourPurchasedDuringTheEndedDiscount, LongListedTourPurchasedOnTheLastDayOfTheEndedDiscount, LongListedTourPurchasedTheDayAfterTheEndedDiscount,
            ShortlyListedTourPurchasedOnItsListingDay, ShortlyListedTourPurchasedDuringTheEndedDiscount, ShortlyListedTourPurchasedAfterTheEndedDiscount];
}
