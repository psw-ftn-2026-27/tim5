using Microsoft.EntityFrameworkCore;
using Payment.Application.Bundles;
using Payment.Application.Bundling;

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
        var productNames = await _dbContext.Products
            .Where(product => productIds.Contains(product.EntityId))
            .ToDictionaryAsync(product => product.EntityId, product => product.Name);

        return bundles.Select(bundle => new BundleDto(
            bundle.Id,
            bundle.Name,
            bundle.Price,
            bundle.Status,
            bundle.ProductIds.Select(productId => new BundleProductDto(productId, productNames[productId])).ToList())).ToList();
    }
}
