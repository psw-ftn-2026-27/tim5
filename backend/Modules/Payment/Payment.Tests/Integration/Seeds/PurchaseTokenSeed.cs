using Payment.Domain.PurchaseTokens;

namespace Payment.Tests.Integration.Seeds;

internal static class PurchaseTokenSeed
{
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

    public static PurchaseToken[] All =>
        [PaidTourPurchasedByTouristWithoutCart, PaidTourPurchasedFirstByTouristWithTwoPurchases,
            SecondPaidTourPurchasedLaterByTouristWithTwoPurchases, PaidTourPurchasedByAnotherTourist,
            ZeroCostTourPurchasedWithoutWalletTransaction, PaidTourOwnedByBundleBuyer];
}
