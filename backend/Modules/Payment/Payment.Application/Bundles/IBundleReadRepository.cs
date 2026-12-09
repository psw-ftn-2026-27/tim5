using Payment.Application.Bundling;

namespace Payment.Application.Bundles;

public interface IBundleReadRepository
{
    Task<IReadOnlyList<BundleDto>> GetByOwnerAsync(Guid ownerId);
}
