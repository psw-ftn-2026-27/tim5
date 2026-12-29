using Payment.Domain.EarningEntries;
using Payment.Domain.PlatformCommissions;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class EarningEntrySeed
{
    private static readonly DateTime TodayAtNoon = DateTime.UtcNow.Date.AddHours(12);
    public static readonly Guid PaidAuthorId = Guid.Parse("00000000-0000-0000-0002-000000000015");

    public static readonly EarningEntry OctoberEntryOfExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000001"),
        ProductSeed.SecondPaidTour.EntityId,
        WellKnownUsers.Explorer,
        200,
        200,
        200,
        null,
        null,
        null,
        new CommissionPercentage(20),
        new DateTime(2026, 10, 12, 10, 0, 0, DateTimeKind.Utc));

    public static readonly EarningEntry NovemberEntryOfExplorer = new(
        PurchaseSeed.PurchaseOfExplorer.Id,
        ProductSeed.PaidTour.EntityId,
        WellKnownUsers.Explorer,
        150,
        150,
        150,
        null,
        null,
        null,
        new CommissionPercentage(20),
        new DateTime(2026, 11, 16, 10, 0, 0, DateTimeKind.Utc));

    public static readonly EarningEntry NovemberEntryOfSecondExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000002"),
        ProductSeed.OtherOwnersTour.EntityId,
        WellKnownUsers.SecondExplorer,
        180,
        180,
        180,
        null,
        null,
        null,
        new CommissionPercentage(20),
        new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));

    public static readonly EarningEntry RecentSaleWithDiscountAndCouponOfExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000101"),
        ProductSeed.SecondPaidTour.EntityId,
        WellKnownUsers.Explorer,
        200,
        112,
        140,
        DiscountSeed.ActiveDiscountOfExplorer.Id,
        CouponSeed.CartWideTwentyPercentCoupon.Id,
        null,
        new CommissionPercentage(20),
        TodayAtNoon.AddDays(-1));

    public static readonly EarningEntry RecentSaleOfSecondExplorerInTheSamePurchase = new(
        RecentSaleWithDiscountAndCouponOfExplorer.PurchaseId,
        ProductSeed.OtherOwnersTour.EntityId,
        WellKnownUsers.SecondExplorer,
        180,
        180,
        180,
        null,
        null,
        null,
        new CommissionPercentage(20),
        TodayAtNoon.AddDays(-1));

    public static readonly EarningEntry RecentSaleWithCouponAtOddCommissionOfExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000102"),
        ProductSeed.PaidTour.EntityId,
        WellKnownUsers.Explorer,
        150,
        128,
        150,
        null,
        CouponSeed.ExplorersCoupon.Id,
        null,
        new CommissionPercentage(25),
        TodayAtNoon.AddDays(-3));

    public static readonly EarningEntry RecentBundleSaleWithCouponFirstProductOfExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000103"),
        ProductSeed.PaidTour.EntityId,
        WellKnownUsers.Explorer,
        150,
        103,
        129,
        null,
        CouponSeed.CartWideTwentyPercentCoupon.Id,
        BundleSeed.PublishedBundleOfExplorer.Id,
        new CommissionPercentage(20),
        TodayAtNoon.AddDays(-5));

    public static readonly EarningEntry RecentBundleSaleWithCouponSecondProductOfExplorer = new(
        RecentBundleSaleWithCouponFirstProductOfExplorer.PurchaseId,
        ProductSeed.SecondPaidTour.EntityId,
        WellKnownUsers.Explorer,
        200,
        137,
        171,
        null,
        CouponSeed.CartWideTwentyPercentCoupon.Id,
        BundleSeed.PublishedBundleOfExplorer.Id,
        new CommissionPercentage(20),
        TodayAtNoon.AddDays(-5));

    public static readonly EarningEntry RecentSaleWithDiscountAndCouponWithoutPriceBeforeCouponOfExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000104"),
        ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
        WellKnownUsers.Explorer,
        140,
        73,
        null,
        DiscountSeed.EndedDiscountWithSalesOfExplorer.Id,
        CouponSeed.CartWideTwentyPercentCoupon.Id,
        null,
        new CommissionPercentage(20),
        TodayAtNoon.AddDays(-25));

    public static readonly EarningEntry SaleOnTheFirstDayOfTheLast30DaysOfExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000105"),
        ProductSeed.PaidTour.EntityId,
        WellKnownUsers.Explorer,
        150,
        150,
        150,
        null,
        null,
        null,
        new CommissionPercentage(20),
        TodayAtNoon.AddDays(-29));

    public static readonly EarningEntry SaleTheDayBeforeTheLast30DaysOfExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000106"),
        ProductSeed.PaidTour.EntityId,
        WellKnownUsers.Explorer,
        150,
        150,
        150,
        null,
        null,
        null,
        new CommissionPercentage(20),
        TodayAtNoon.AddDays(-30));

    public static readonly EarningEntry OctoberEntryOfSecondExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000003"),
        ProductSeed.OtherOwnersTour.EntityId,
        WellKnownUsers.SecondExplorer,
        250,
        250,
        250,
        null,
        null,
        null,
        new CommissionPercentage(20),
        new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc));

    public static readonly EarningEntry SeptemberEntryOfPaidAuthor = new(
        Guid.Parse("00000000-0000-0000-0007-000000000004"),
        ProductSeed.PaidTour.EntityId,
        PaidAuthorId,
        100,
        100,
        100,
        null,
        null,
        null,
        new CommissionPercentage(20),
        new DateTime(2026, 9, 15, 10, 0, 0, DateTimeKind.Utc));

    public static EarningEntry[] All => [OctoberEntryOfExplorer, NovemberEntryOfExplorer, NovemberEntryOfSecondExplorer,
        OctoberEntryOfSecondExplorer, SeptemberEntryOfPaidAuthor,
        RecentSaleWithDiscountAndCouponOfExplorer, RecentSaleOfSecondExplorerInTheSamePurchase, RecentSaleWithCouponAtOddCommissionOfExplorer,
        RecentBundleSaleWithCouponFirstProductOfExplorer, RecentBundleSaleWithCouponSecondProductOfExplorer,
        RecentSaleWithDiscountAndCouponWithoutPriceBeforeCouponOfExplorer, SaleOnTheFirstDayOfTheLast30DaysOfExplorer,
        SaleTheDayBeforeTheLast30DaysOfExplorer];
}
