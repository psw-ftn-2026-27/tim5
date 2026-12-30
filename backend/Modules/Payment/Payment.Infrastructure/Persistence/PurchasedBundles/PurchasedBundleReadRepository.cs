using Microsoft.EntityFrameworkCore;
using Payment.Application.Bundles;
using Payment.Application.PurchasedBundles;
using Payment.Application.Purchasing;
using Payment.Application.UsageReporting;

namespace Payment.Infrastructure.Persistence.PurchasedBundles;

internal sealed class PurchasedBundleReadRepository : IPurchasedBundleReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public PurchasedBundleReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<PurchasedBundleDto>> GetByTouristAsync(Guid touristId)
    {
        var purchasedBundles = await _dbContext.PurchasedBundles
            .Where(purchasedBundle => purchasedBundle.TouristId == touristId)
            .Join(
                _dbContext.Bundles,
                purchasedBundle => purchasedBundle.BundleId,
                bundle => bundle.Id,
                (purchasedBundle, bundle) => new
                {
                    purchasedBundle.BundleId,
                    bundle.Name,
                    bundle.ProductIds,
                    purchasedBundle.PaidPrice,
                    purchasedBundle.PurchasedAt
                })
            .OrderByDescending(purchasedBundle => purchasedBundle.PurchasedAt)
            .ToListAsync();

        var productIds = purchasedBundles.SelectMany(purchasedBundle => purchasedBundle.ProductIds).Distinct().ToList();
        var productNames = await _dbContext.Products
            .Where(product => productIds.Contains(product.EntityId))
            .ToDictionaryAsync(product => product.EntityId, product => product.Name);

        return purchasedBundles
            .Select(purchasedBundle => new PurchasedBundleDto(
                purchasedBundle.BundleId,
                purchasedBundle.Name,
                purchasedBundle.ProductIds.Select(productId => new BundleProductDto(productId, productNames[productId])).ToList(),
                purchasedBundle.PaidPrice,
                purchasedBundle.PurchasedAt))
            .ToList();
    }

    public async Task<IReadOnlyList<BuyerReadItemDto>> GetBuyersAsync(IReadOnlyCollection<Guid> bundleIds)
    {
        return await _dbContext.PurchasedBundles
            .Where(purchasedBundle => bundleIds.Contains(purchasedBundle.BundleId))
            .Select(purchasedBundle => new BuyerReadItemDto(purchasedBundle.BundleId, purchasedBundle.TouristId))
            .ToListAsync();
    }
}
