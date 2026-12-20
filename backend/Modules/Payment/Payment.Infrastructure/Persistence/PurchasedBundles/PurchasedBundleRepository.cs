using Payment.Application.PurchasedBundles;
using Payment.Domain.PurchasedBundles;

namespace Payment.Infrastructure.Persistence.PurchasedBundles;

internal sealed class PurchasedBundleRepository : IPurchasedBundleRepository
{
    private readonly PaymentDbContext _dbContext;

    public PurchasedBundleRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(PurchasedBundle purchasedBundle)
    {
        _dbContext.PurchasedBundles.Add(purchasedBundle);
    }
}
