using Payment.Application.PurchaseTokens;

namespace Payment.Application.Purchasing;

public sealed class PurchasingQueries
{
    private readonly IPurchaseTokenReadRepository _purchaseTokenReadRepository;

    public PurchasingQueries(IPurchaseTokenReadRepository purchaseTokenReadRepository)
    {
        _purchaseTokenReadRepository = purchaseTokenReadRepository;
    }

    public Task<bool> HasPurchasedAsync(Guid touristId, Guid tourId)
    {
        return _purchaseTokenReadRepository.ExistsAsync(touristId, tourId);
    }

    public Task<List<PurchasedTourDto>> GetMyPurchasesAsync(Guid touristId)
    {
        return _purchaseTokenReadRepository.GetPurchasedToursAsync(touristId);
    }
}
