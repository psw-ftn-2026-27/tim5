namespace Payment.Domain.Usage;

// The tourists who acquired one product, singly or through a bundle.
public sealed record ProductBuyers(Guid EntityId, IReadOnlyCollection<Guid> BuyerIds);
