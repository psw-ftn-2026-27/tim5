using Payment.Application.Bundles;
using Payment.Application.Products;

namespace Payment.Application.Bundling;

public sealed class BundlingQueries
{
    private readonly IBundleReadRepository _bundleReadRepository;
    private readonly IProductReadRepository _productReadRepository;

    public BundlingQueries(IBundleReadRepository bundleReadRepository, IProductReadRepository productReadRepository)
    {
        _bundleReadRepository = bundleReadRepository;
        _productReadRepository = productReadRepository;
    }

    public async Task<IReadOnlyList<BundleDto>> GetMyBundlesAsync(Guid ownerId)
    {
        return await _bundleReadRepository.GetByOwnerAsync(ownerId);
    }

    public async Task<IReadOnlyList<BundleableProductDto>> GetBundleableProductsAsync(Guid ownerId)
    {
        return await _productReadRepository.GetBundleableProductsAsync(ownerId);
    }
}
