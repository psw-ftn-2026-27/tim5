using Payment.Application.Bundles;
using Payment.Domain.Bundles;

namespace Payment.Application.Bundling;

// CurrentProductPriceSum and IsPriceNoLongerBelowSum are set only for a published bundle.
public sealed record BundleDto(
    Guid Id,
    string Name,
    int Price,
    BundleStatus Status,
    IReadOnlyList<BundleProductDto> Products,
    int? CurrentProductPriceSum,
    bool? IsPriceNoLongerBelowSum);
