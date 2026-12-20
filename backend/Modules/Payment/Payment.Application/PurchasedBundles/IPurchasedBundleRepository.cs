using Payment.Domain.PurchasedBundles;

namespace Payment.Application.PurchasedBundles;

public interface IPurchasedBundleRepository
{
    void Add(PurchasedBundle purchasedBundle);
}
