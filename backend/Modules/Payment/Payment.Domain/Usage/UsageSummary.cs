namespace Payment.Domain.Usage;

public sealed record UsageSummary(
    IReadOnlyList<ProductUsage> Products,
    IReadOnlyList<BundleUsage> Bundles,
    IReadOnlyList<ProductUsage> HighlightedProducts);
