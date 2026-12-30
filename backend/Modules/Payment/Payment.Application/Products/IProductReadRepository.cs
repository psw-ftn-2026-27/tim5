using Payment.Application.Bundling;
using Payment.Application.Discounting;
using Payment.Application.Listing;
using Payment.Application.UsageReporting;

namespace Payment.Application.Products;

public interface IProductReadRepository
{
    Task<Dictionary<Guid, int>> GetPricesAsync(IReadOnlyCollection<Guid> entityIds);
    Task<IReadOnlyList<ProductPriceReadItemDto>> GetPriceDetailsAsync(IReadOnlyCollection<Guid> entityIds);
    Task<IReadOnlyList<MyProductDto>> GetMyProductsAsync(Guid ownerId);
    Task<IReadOnlyList<DiscountableProductDto>> GetDiscountableProductsAsync(Guid ownerId);
    Task<IReadOnlyList<BundleableProductDto>> GetBundleableProductsAsync(Guid ownerId);
    Task<IReadOnlyList<UsageProductReadItemDto>> GetUsageProductsAsync(Guid ownerId);
}
