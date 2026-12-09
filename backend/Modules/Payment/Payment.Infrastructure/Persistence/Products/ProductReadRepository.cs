using Microsoft.EntityFrameworkCore;
using Payment.Application.Bundling;
using Payment.Application.Discounting;
using Payment.Application.Products;
using Payment.Application.Listing;
using Payment.Application.Shopping;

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

    public Task<ProductDto?> GetByEntityAsync(Guid entityId)
    {
        return _dbContext.Products
            .Where(product => product.EntityId == entityId && !product.IsArchived)
            .Select(product => new ProductDto(product.Name, product.Price.Value))
            .FirstOrDefaultAsync();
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
            .Where(product => product.OwnerId == ownerId && !product.IsArchived)
            .Where(product => !_dbContext.Bundles.Any(bundle => bundle.Id == product.EntityId))
            .OrderBy(product => product.Name)
            .Select(product => new BundleableProductDto(product.EntityId, product.Name, product.Price.Value))
            .ToListAsync();
    }
}
