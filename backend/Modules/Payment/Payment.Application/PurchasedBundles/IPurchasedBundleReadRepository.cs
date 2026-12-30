using Payment.Application.Purchasing;
using Payment.Application.UsageReporting;

namespace Payment.Application.PurchasedBundles;

public interface IPurchasedBundleReadRepository
{
    Task<List<PurchasedBundleDto>> GetByTouristAsync(Guid touristId);
    Task<IReadOnlyList<BuyerReadItemDto>> GetBuyersAsync(IReadOnlyCollection<Guid> bundleIds);
}
