using Exploration.Contracts;
using Games.Contracts;
using Payment.Application.Bundles;
using Payment.Application.Products;
using Payment.Domain.Bundles;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Application.Bundling;

public sealed class BundlingService
{
    private readonly IBundleRepository _bundleRepository;
    private readonly IProductRepository _productRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IGamesApi _gamesApi;
    private readonly IUnitOfWork _unitOfWork;

    public BundlingService(
        IBundleRepository bundleRepository,
        IProductRepository productRepository,
        IExplorationApi explorationApi,
        IGamesApi gamesApi,
        IUnitOfWork unitOfWork)
    {
        _bundleRepository = bundleRepository;
        _productRepository = productRepository;
        _explorationApi = explorationApi;
        _gamesApi = gamesApi;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreatedBundleDto> CreateBundleAsync(Guid ownerId, SaveBundleDto dto)
    {
        var products = await GetBundleProductsAsync(dto.ProductIds);

        var bundle = new Bundle(ownerId, dto.Name, new Price(dto.Price), products);

        _bundleRepository.Add(bundle);
        await _unitOfWork.SaveChangesAsync();

        return new CreatedBundleDto(bundle.Id);
    }

    public async Task ChangeBundleAsync(Guid ownerId, Guid bundleId, SaveBundleDto dto)
    {
        var bundle = await GetBundleAsync(bundleId);
        var products = await GetBundleProductsAsync(dto.ProductIds);

        bundle.Change(ownerId, dto.Name, new Price(dto.Price), products);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteBundleAsync(Guid ownerId, Guid bundleId)
    {
        var bundle = await GetBundleAsync(bundleId);

        bundle.Delete(ownerId);
        _bundleRepository.Remove(bundle);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task PublishBundleAsync(Guid ownerId, Guid bundleId)
    {
        var bundle = await GetBundleAsync(bundleId);
        var products = await GetBundleProductsAsync(bundle.ProductIds);

        bundle.Publish(ownerId, products);
        _productRepository.Add(new Product(bundle.Id, bundle.Name, bundle.OwnerId, bundle.Price, DateOnly.FromDateTime(DateTime.UtcNow)));

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ArchiveBundleAsync(Guid ownerId, Guid bundleId)
    {
        var bundle = await GetBundleAsync(bundleId);

        bundle.Archive(ownerId);

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Bundle> GetBundleAsync(Guid bundleId)
    {
        return await _bundleRepository.GetByIdAsync(bundleId)
            ?? throw new NotFoundException("The bundle does not exist.");
    }

    // Keeps the requested order and any repeated ID, so the bundle itself can reject a duplicate.
    private async Task<List<BundleProduct>> GetBundleProductsAsync(IReadOnlyCollection<Guid> productIds)
    {
        var distinctIds = productIds.Distinct().ToList();
        var products = await _productRepository.GetByEntitiesAsync(distinctIds);
        if (products.Count != distinctIds.Count)
        {
            throw new NotFoundException("A product in the bundle does not exist.");
        }

        var bundleIds = (await _bundleRepository.GetByIdsAsync(distinctIds)).Select(bundle => bundle.Id).ToList();
        var unavailableTourIds = await _explorationApi.GetUnavailableToursAsync(distinctIds);
        var unavailableHuntIds = await _gamesApi.GetUnavailableHuntsAsync(distinctIds);
        var unavailableIds = unavailableTourIds.Union(unavailableHuntIds).ToList();
        var productsById = products.ToDictionary(product => product.EntityId);
        return productIds
            .Select(productId => productsById[productId])
            .Select(product => new BundleProduct(
                product.EntityId, product.Name, product.OwnerId, product.Price, unavailableIds.Contains(product.EntityId), bundleIds.Contains(product.EntityId)))
            .ToList();
    }
}
