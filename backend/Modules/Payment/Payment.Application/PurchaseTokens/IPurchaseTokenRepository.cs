using Payment.Domain.PurchaseTokens;

namespace Payment.Application.PurchaseTokens;

public interface IPurchaseTokenRepository
{
    Task<PurchaseToken?> GetByTouristAndEntityAsync(Guid touristId, Guid entityId);
    void Add(PurchaseToken token);
}
