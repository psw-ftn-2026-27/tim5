using Shared.Domain;

namespace Payment.Domain.PurchasedBundles;

public sealed class PurchasedBundle : AggregateRoot
{
    public Guid TouristId { get; private set; }
    public Guid BundleId { get; private set; }
    public int PaidPrice { get; private set; }
    public DateTime PurchasedAt { get; private set; }

    private PurchasedBundle() { }

    public PurchasedBundle(Guid touristId, Guid bundleId, int paidPrice, DateTime purchasedAt) : base(Guid.NewGuid())
    {
        TouristId = touristId;
        BundleId = bundleId;
        PaidPrice = paidPrice;
        PurchasedAt = purchasedAt;
    }
}
