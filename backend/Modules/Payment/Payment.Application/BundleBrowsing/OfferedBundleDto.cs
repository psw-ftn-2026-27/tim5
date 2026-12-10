using Payment.Application.Bundles;

namespace Payment.Application.BundleBrowsing;

public sealed record OfferedBundleDto(Guid Id, string Name, int Price, IReadOnlyList<BundleProductDto> Products);
