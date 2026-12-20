using Payment.Application.Bundles;

namespace Payment.Application.Purchasing;

public sealed record PurchasedBundleDto(
    Guid BundleId,
    string Name,
    List<BundleProductDto> Products,
    int PaidPrice,
    DateTime PurchasedAt);
