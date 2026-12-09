using Payment.Application.PurchasedBundles;
using Payment.Application.PurchaseTokens;

namespace Payment.Application.Purchasing;

public sealed class PurchasingQueries
{
    private readonly IPurchaseTokenReadRepository _purchaseTokenReadRepository;
    private readonly IPurchasedBundleReadRepository _purchasedBundleReadRepository;

    public PurchasingQueries(
        IPurchaseTokenReadRepository purchaseTokenReadRepository,
        IPurchasedBundleReadRepository purchasedBundleReadRepository)
    {
        _purchaseTokenReadRepository = purchaseTokenReadRepository;
        _purchasedBundleReadRepository = purchasedBundleReadRepository;
    }

    public Task<bool> HasPurchasedAsync(Guid touristId, Guid tourId)
    {
        return _purchaseTokenReadRepository.ExistsAsync(touristId, tourId);
    }

    public Task<List<PurchasedTourDto>> GetMyPurchasesAsync(Guid touristId)
    {
        return _purchaseTokenReadRepository.GetPurchasedToursAsync(touristId);
    }

    public Task<List<PurchasedBundleDto>> GetMyPurchasedBundlesAsync(Guid touristId)
    {
        return _purchasedBundleReadRepository.GetByTouristAsync(touristId);
    }
}
