using Shared.Domain;

namespace Payment.Domain.PurchaseTokens;

public sealed class PurchaseToken : AggregateRoot
{
    public Guid TouristId { get; private set; }
    public Guid EntityId { get; private set; }
    public DateTime PurchasedAt { get; private set; }

    private PurchaseToken() { }

    public PurchaseToken(Guid touristId, Guid entityId, DateTime purchasedAt) : base(Guid.NewGuid())
    {
        TouristId = touristId;
        EntityId = entityId;
        PurchasedAt = purchasedAt;
    }
}
