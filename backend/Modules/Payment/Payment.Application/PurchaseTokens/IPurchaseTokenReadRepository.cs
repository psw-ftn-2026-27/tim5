using Payment.Application.Purchasing;
using Payment.Application.UsageReporting;

namespace Payment.Application.PurchaseTokens;

public interface IPurchaseTokenReadRepository
{
    Task<bool> ExistsAsync(Guid touristId, Guid entityId);
    Task<List<PurchasedTourDto>> GetPurchasedToursAsync(Guid touristId);
    Task<IReadOnlyList<int>> CountPurchasesAsync(IReadOnlyList<PurchasePeriodDto> periods);
    Task<IReadOnlyList<BuyerReadItemDto>> GetBuyersAsync(IReadOnlyCollection<Guid> entityIds);
}
