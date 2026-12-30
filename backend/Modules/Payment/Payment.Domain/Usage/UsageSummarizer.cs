namespace Payment.Domain.Usage;

public sealed class UsageSummarizer
{
    private const int MaxHighlightedProducts = 3;
    private const int MinBuyersToHighlight = 5;

    // Only sold products and bundles are summarized. Usage of a user who is not a buyer is not counted.
    public UsageSummary Summarize(
        IReadOnlyList<ProductBuyers> products,
        IReadOnlyList<BundleBuyers> bundles,
        IReadOnlyList<UsageRecord> records)
    {
        var productUsages = products
            .Where(product => product.BuyerIds.Count > 0)
            .Select(product => SummarizeProduct(product, records))
            .ToList();

        var bundleUsages = bundles
            .Where(bundle => bundle.BuyerIds.Count > 0)
            .Select(bundle => SummarizeBundle(bundle, records))
            .ToList();

        var highlightedProducts = productUsages
            .Where(usage => usage.BuyerCount >= MinBuyersToHighlight && usage.NotStartedPercentage > 0)
            .OrderByDescending(usage => usage.NotStartedPercentage)
            .Take(MaxHighlightedProducts)
            .ToList();

        return new UsageSummary(productUsages, bundleUsages, highlightedProducts);
    }

    private static ProductUsage SummarizeProduct(ProductBuyers product, IReadOnlyList<UsageRecord> records)
    {
        var buyerIds = product.BuyerIds.ToHashSet();
        var buyerRecords = records
            .Where(record => record.EntityId == product.EntityId && buyerIds.Contains(record.UserId))
            .ToList();

        var startedCount = buyerRecords.Select(record => record.UserId).Distinct().Count();
        var completedCount = buyerRecords.Where(record => record.Completed).Select(record => record.UserId).Distinct().Count();
        var ratings = buyerRecords.Where(record => record.Rating is not null).Select(record => record.Rating!.Value).ToList();
        decimal? averageRating = ratings.Count == 0 ? null : (decimal)ratings.Sum() / ratings.Count;

        return new ProductUsage(
            product.EntityId,
            buyerIds.Count,
            Percentage(startedCount, buyerIds.Count),
            Percentage(completedCount, buyerIds.Count),
            averageRating);
    }

    private static BundleUsage SummarizeBundle(BundleBuyers bundle, IReadOnlyList<UsageRecord> records)
    {
        var buyerIds = bundle.BuyerIds.ToHashSet();
        var completedCounts = buyerIds
            .Select(buyerId => bundle.ProductIds.Count(productId => records.Any(record =>
                record.EntityId == productId && record.UserId == buyerId && record.Completed)))
            .ToList();

        return new BundleUsage(
            bundle.BundleId,
            buyerIds.Count,
            completedCounts.Count(count => count == bundle.ProductIds.Count),
            completedCounts.Count(count => count > 0 && count < bundle.ProductIds.Count),
            completedCounts.Count(count => count == 0));
    }

    private static decimal Percentage(int count, int buyerCount) => 100m * count / buyerCount;
}
