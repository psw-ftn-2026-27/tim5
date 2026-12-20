using Payment.Application.Purchasing;

namespace Payment.Application.PurchaseTokens;

public interface IPurchaseTokenReadRepository
{
    Task<bool> ExistsAsync(Guid touristId, Guid entityId);
    Task<List<PurchasedTourDto>> GetPurchasedToursAsync(Guid touristId);
    Task<IReadOnlyList<int>> CountPurchasesAsync(IReadOnlyList<PurchasePeriodDto> periods);
}
