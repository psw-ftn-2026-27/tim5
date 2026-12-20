using Exploration.Contracts;
using Games.Contracts;
using Payment.Application.Bundles;
using Payment.Application.Products;

namespace Payment.Application.Bundling;

public sealed class BundlingQueries
{
    private readonly IBundleReadRepository _bundleReadRepository;
    private readonly IProductReadRepository _productReadRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IGamesApi _gamesApi;

    public BundlingQueries(
        IBundleReadRepository bundleReadRepository,
        IProductReadRepository productReadRepository,
        IExplorationApi explorationApi,
        IGamesApi gamesApi)
    {
        _bundleReadRepository = bundleReadRepository;
        _productReadRepository = productReadRepository;
        _explorationApi = explorationApi;
        _gamesApi = gamesApi;
    }

    public async Task<IReadOnlyList<BundleDto>> GetMyBundlesAsync(Guid ownerId)
    {
        return await _bundleReadRepository.GetByOwnerAsync(ownerId);
    }

    public async Task<IReadOnlyList<BundleableProductDto>> GetBundleableProductsAsync(Guid ownerId)
    {
        var products = await _productReadRepository.GetBundleableProductsAsync(ownerId);
        var productIds = products.Select(product => product.ProductId).ToList();
        var unavailableTourIds = await _explorationApi.GetUnavailableToursAsync(productIds);
        var unavailableHuntIds = await _gamesApi.GetUnavailableHuntsAsync(productIds);

        return products
            .Where(product => !unavailableTourIds.Contains(product.ProductId) && !unavailableHuntIds.Contains(product.ProductId))
            .ToList();
    }
}
