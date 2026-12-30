using Microsoft.EntityFrameworkCore;
using Payment.Application.BundleBrowsing;
using Payment.Application.Bundles;
using Payment.Application.Bundling;
using Payment.Application.UsageReporting;
using Payment.Domain.Bundles;

namespace Payment.Infrastructure.Persistence.Bundles;

internal sealed class BundleReadRepository : IBundleReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public BundleReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<BundleDto>> GetByOwnerAsync(Guid ownerId)
    {
        var bundles = await _dbContext.Bundles
            .Where(bundle => bundle.OwnerId == ownerId)
            .OrderBy(bundle => bundle.Name)
            .Select(bundle => new
            {
                bundle.Id,
                bundle.Name,
                Price = bundle.Price.Value,
                bundle.Status,
                bundle.ProductIds
            })
            .ToListAsync();

        var productIds = bundles.SelectMany(bundle => bundle.ProductIds).Distinct().ToList();
        var products = await _dbContext.Products
            .Where(product => productIds.Contains(product.EntityId))
            .ToDictionaryAsync(product => product.EntityId, product => new { product.Name, Price = product.Price.Value });

        return bundles.Select(bundle =>
        {
            int? currentProductPriceSum = bundle.Status == BundleStatus.Published
                ? bundle.ProductIds.Sum(productId => products[productId].Price)
                : null;

            return new BundleDto(
                bundle.Id,
                bundle.Name,
                bundle.Price,
                bundle.Status,
                bundle.ProductIds.Select(productId => new BundleProductDto(productId, products[productId].Name)).ToList(),
                currentProductPriceSum,
                currentProductPriceSum is null ? null : bundle.Price >= currentProductPriceSum);
        }).ToList();
    }

    public async Task<IReadOnlyList<OfferedBundleDto>> GetPublishedByNameAsync(string? name)
    {
        var query = _dbContext.Bundles.Where(bundle => bundle.Status == BundleStatus.Published);
        if (!string.IsNullOrWhiteSpace(name))
        {
            var fragment = name.Trim().ToLower();
            query = query.Where(bundle => bundle.Name.ToLower().Contains(fragment));
        }

        var bundles = await query
            .OrderBy(bundle => bundle.Name)
            .Select(bundle => new
            {
                bundle.Id,
                bundle.Name,
                Price = bundle.Price.Value,
                bundle.ProductIds
            })
            .ToListAsync();

        var productIds = bundles.SelectMany(bundle => bundle.ProductIds).Distinct().ToList();
        var productNames = await _dbContext.Products
            .Where(product => productIds.Contains(product.EntityId))
            .ToDictionaryAsync(product => product.EntityId, product => product.Name);

        return bundles
            .Select(bundle => new OfferedBundleDto(
                bundle.Id,
                bundle.Name,
                bundle.Price,
                bundle.ProductIds.Select(productId => new BundleProductDto(productId, productNames[productId])).ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<UsageBundleReadItemDto>> GetUsageBundlesAsync(Guid ownerId)
    {
        var bundles = await _dbContext.Bundles
            .Where(bundle => bundle.OwnerId == ownerId)
            .OrderBy(bundle => bundle.Name)
            .Select(bundle => new { bundle.Id, bundle.Name, bundle.ProductIds })
            .ToListAsync();

        return bundles.Select(bundle => new UsageBundleReadItemDto(bundle.Id, bundle.Name, bundle.ProductIds)).ToList();
    }
}
