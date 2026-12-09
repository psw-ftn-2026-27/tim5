using Microsoft.EntityFrameworkCore;
using Payment.Application.PurchaseTokens;
using Payment.Domain.PurchaseTokens;

namespace Payment.Infrastructure.Persistence.PurchaseTokens;

internal sealed class PurchaseTokenRepository : IPurchaseTokenRepository
{
    private readonly PaymentDbContext _dbContext;

    public PurchaseTokenRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<PurchaseToken?> GetByTouristAndEntityAsync(Guid touristId, Guid entityId)
    {
        return _dbContext.PurchaseTokens
            .FirstOrDefaultAsync(token => token.TouristId == touristId && token.EntityId == entityId);
    }

    public Task<List<PurchaseToken>> GetByTouristAndEntitiesAsync(Guid touristId, IReadOnlyCollection<Guid> entityIds)
    {
        return _dbContext.PurchaseTokens
            .Where(token => token.TouristId == touristId && entityIds.Contains(token.EntityId))
            .ToListAsync();
    }

    public void Add(PurchaseToken token)
    {
        _dbContext.PurchaseTokens.Add(token);
    }
}
