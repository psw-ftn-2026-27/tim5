using Payment.Application.Purchasing;

namespace Payment.Application.PurchasedBundles;

public interface IPurchasedBundleReadRepository
{
    Task<List<PurchasedBundleDto>> GetByTouristAsync(Guid touristId);
}
