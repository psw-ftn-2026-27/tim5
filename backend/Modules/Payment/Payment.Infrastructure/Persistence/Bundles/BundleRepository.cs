using Microsoft.EntityFrameworkCore;
using Payment.Application.Bundles;
using Payment.Domain.Bundles;

namespace Payment.Infrastructure.Persistence.Bundles;

internal sealed class BundleRepository : IBundleRepository
{
    private readonly PaymentDbContext _dbContext;

    public BundleRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Bundle?> GetByIdAsync(Guid id)
    {
        return _dbContext.Bundles.FirstOrDefaultAsync(bundle => bundle.Id == id);
    }

    public Task<List<Bundle>> GetByIdsAsync(IReadOnlyCollection<Guid> ids)
    {
        return _dbContext.Bundles.Where(bundle => ids.Contains(bundle.Id)).ToListAsync();
    }

    public Task<List<Bundle>> GetContainingProductAsync(Guid productId)
    {
        return _dbContext.Bundles.Where(bundle => bundle.ProductIds.Contains(productId)).ToListAsync();
    }

    public void Add(Bundle bundle)
    {
        _dbContext.Bundles.Add(bundle);
    }

    public void Remove(Bundle bundle)
    {
        _dbContext.Bundles.Remove(bundle);
    }
}
