using Payment.Domain.Bundles;
using Payment.Domain.PlatformCommissions;
using Payment.Domain.ShoppingCarts;

namespace Payment.Domain.EarningEntries;

public sealed class EarningsSplitter
{
    // One earning entry for every sold product. A bundle is split over the products it unlocks for the buyer,
    // its price before the coupon in the same proportion as its paid price.
    public IReadOnlyList<EarningEntry> Split(
        Guid purchaseId,
        IReadOnlyList<SoldItem> items,
        CheckoutCalculation calculation,
        IReadOnlyDictionary<Guid, IReadOnlyList<BundleProduct>> unlockedBundleProducts,
        PlatformCommission commission,
        DateTime now)
    {
        var entries = new List<EarningEntry>();
        foreach (var item in items)
        {
            // The paid price is the price before the gift card, which pays for the cart but not for the author.
            var paidPrice = calculation.PricesBeforeGiftCard[item.EntityId];
            var couponId = paidPrice < item.Price ? calculation.CouponId : null;

            if (!unlockedBundleProducts.TryGetValue(item.EntityId, out var bundleProducts))
            {
                entries.Add(new EarningEntry(
                    purchaseId, item.EntityId, item.AuthorId, item.FullPrice, paidPrice, item.Price,
                    item.DiscountId, couponId, null, commission.Rate, now));
                continue;
            }

            var weights = bundleProducts.Select(product => product.Price.Value).ToList();
            var parts = SplitProportionally(paidPrice, weights);
            var partsBeforeCoupon = SplitProportionally(item.Price, weights);
            for (var index = 0; index < bundleProducts.Count; index++)
            {
                var product = bundleProducts[index];
                entries.Add(new EarningEntry(
                    purchaseId, product.ProductId, product.OwnerId, product.Price.Value, parts[index], partsBeforeCoupon[index],
                    null, couponId, item.EntityId, commission.Rate, now));
            }
        }

        return entries;
    }

    // Each part is rounded down to a whole EC, and the EC left over goes to the first part, so the parts add up to the amount.
    private static int[] SplitProportionally(int amount, IReadOnlyList<int> weights)
    {
        var weightSum = weights.Sum();
        var parts = weights.Select(weight => weightSum == 0 ? 0 : amount * weight / weightSum).ToArray();
        parts[0] += amount - parts.Sum();
        return parts;
    }
}
