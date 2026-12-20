using Payment.Domain.PurchaseTokens;

namespace Payment.Application.PurchaseTokens;

public interface IPurchaseTokenRepository
{
    Task<PurchaseToken?> GetByTouristAndEntityAsync(Guid touristId, Guid entityId);
    Task<List<PurchaseToken>> GetByTouristAndEntitiesAsync(Guid touristId, IReadOnlyCollection<Guid> entityIds);
    void Add(PurchaseToken token);
}
