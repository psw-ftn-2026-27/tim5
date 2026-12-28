namespace Payment.Tests.Integration.Seeds;

internal static class PaymentSeed
{
    public static object[] All => [.. WalletSeed.All, .. ProductSeed.All, .. ShoppingCartSeed.All, .. PurchaseTokenSeed.All, .. GiftCardSeed.All, .. CouponSeed.All, .. PurchaseSeed.All, .. DiscountSeed.All, .. BundleSeed.All, .. PurchasedBundleSeed.All, .. EarningEntrySeed.All, .. EarningsStatementSeed.All];
}
