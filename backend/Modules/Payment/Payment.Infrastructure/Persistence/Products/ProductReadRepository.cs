using Microsoft.EntityFrameworkCore;
using Payment.Application.Bundling;
using Payment.Application.Discounting;
using Payment.Application.Products;
using Payment.Application.Listing;
using Payment.Application.UsageReporting;

namespace Payment.Infrastructure.Persistence.Products;

internal sealed class ProductReadRepository : IProductReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public ProductReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Dictionary<Guid, int>> GetPricesAsync(IReadOnlyCollection<Guid> entityIds)
    {
        return _dbContext.Products
            .Where(product => entityIds.Contains(product.EntityId))
            .Select(product => new { product.EntityId, Price = product.Price.Value })
            .ToDictionaryAsync(product => product.EntityId, product => product.Price);
    }

    public async Task<IReadOnlyList<ProductPriceReadItemDto>> GetPriceDetailsAsync(IReadOnlyCollection<Guid> entityIds)
    {
        var products = await _dbContext.Products
            .Where(product => entityIds.Contains(product.EntityId))
            .Select(product => new { product.EntityId, product.Name, product.OwnerId, FullPrice = product.Price.Value })
            .ToListAsync();

        var productIds = products.Select(product => product.EntityId).ToList();
        var discounts = await _dbContext.Discounts
            .Where(discount => discount.ProductIds.Any(productId => productIds.Contains(productId)))
            .Select(discount => new
            {
                discount.ProductIds,
                Percentage = discount.Percentage.Value,
                discount.Period.StartDate,
                discount.Period.EndDate,
                discount.EndedEarlyAt
            })
            .ToListAsync();

        return products.Select(product => new ProductPriceReadItemDto(
            product.EntityId,
            product.Name,
            product.OwnerId,
            product.FullPrice,
            discounts
                .Where(discount => discount.ProductIds.Contains(product.EntityId))
                .Select(discount => new DiscountTermsReadItemDto(
                    discount.Percentage,
                    discount.StartDate,
                    discount.EndDate,
                    discount.EndedEarlyAt))
                .ToList())).ToList();
    }

    public async Task<IReadOnlyList<MyProductDto>> GetMyProductsAsync(Guid ownerId)
    {
        return await _dbContext.Products
            .Where(product => product.OwnerId == ownerId)
            .OrderBy(product => product.Name)
            .Select(product => new MyProductDto(product.EntityId, product.Name))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<DiscountableProductDto>> GetDiscountableProductsAsync(Guid ownerId)
    {
        return await _dbContext.Products
            .Where(product => product.OwnerId == ownerId && product.Price.Value != 0)
            .OrderBy(product => product.Name)
            .Select(product => new DiscountableProductDto(product.EntityId, product.Name, product.Price.Value))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<BundleableProductDto>> GetBundleableProductsAsync(Guid ownerId)
    {
        return await _dbContext.Products
            .Where(product => product.OwnerId == ownerId)
            .Where(product => !_dbContext.Bundles.Any(bundle => bundle.Id == product.EntityId))
            .OrderBy(product => product.Name)
            .Select(product => new BundleableProductDto(product.EntityId, product.Name, product.Price.Value))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<UsageProductReadItemDto>> GetUsageProductsAsync(Guid ownerId)
    {
        return await _dbContext.Products
            .Where(product => product.OwnerId == ownerId)
            .OrderBy(product => product.Name)
            .Select(product => new UsageProductReadItemDto(product.EntityId, product.Name, product.Price.Value))
            .ToListAsync();
    }
}
