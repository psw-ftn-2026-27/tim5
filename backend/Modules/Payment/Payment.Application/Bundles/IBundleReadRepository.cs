using Payment.Application.BundleBrowsing;
using Payment.Application.Bundling;
using Payment.Application.UsageReporting;

namespace Payment.Application.Bundles;

public interface IBundleReadRepository
{
    Task<IReadOnlyList<BundleDto>> GetByOwnerAsync(Guid ownerId);
    Task<IReadOnlyList<OfferedBundleDto>> GetPublishedByNameAsync(string? name);
    Task<IReadOnlyList<UsageBundleReadItemDto>> GetUsageBundlesAsync(Guid ownerId);
}
