using Payment.Domain.Bundles;

namespace Payment.Application.Bundling;

public sealed record BundleDto(
    Guid Id,
    string Name,
    int Price,
    BundleStatus Status,
    IReadOnlyList<BundleProductDto> Products);
