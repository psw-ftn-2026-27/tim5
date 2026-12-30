namespace Payment.Domain.Usage;

// The tourists who bought one bundle, and the products in it.
public sealed record BundleBuyers(Guid BundleId, IReadOnlyCollection<Guid> ProductIds, IReadOnlyCollection<Guid> BuyerIds);
