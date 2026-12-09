using Payment.Application.Bundles;
using Payment.Application.Products;
using Payment.Domain.Products;

namespace Payment.Application.Listing;

public sealed class ListingService
{
    private readonly IProductRepository _productRepository;
    private readonly IBundleRepository _bundleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ListingService(IProductRepository productRepository, IBundleRepository bundleRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _bundleRepository = bundleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ListAsync(Guid entityId, string name, Guid ownerId, int price)
    {
        var listingPrice = new Price(price);

        var product = await _productRepository.GetByEntityAsync(entityId);
        if (product is null)
        {
            product = new Product(entityId, name, ownerId, listingPrice, DateOnly.FromDateTime(DateTime.UtcNow));
            _productRepository.Add(product);
        }
        else
        {
            product.UpdateListing(name, listingPrice);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ArchiveAsync(Guid entityId)
    {
        var product = await _productRepository.GetByEntityAsync(entityId);
        if (product is null)
        {
            return;
        }

        product.Archive();
        var bundles = await _bundleRepository.GetContainingProductAsync(product.EntityId);
        foreach (var bundle in bundles)
        {
            bundle.ArchiveBecauseProductArchived(product.EntityId);
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
