namespace Payment.Application.UsageReporting;

public sealed record UsageOverviewDto(
    IReadOnlyList<ProductUsageDto> Products,
    IReadOnlyList<BundleUsageDto> Bundles,
    IReadOnlyList<HighlightedProductDto> HighlightedProducts);
