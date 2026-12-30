namespace Payment.Domain.Usage;

// One user who started a product, as the module the product belongs to reports it. Only tours have a rating.
public sealed record UsageRecord(Guid EntityId, Guid UserId, bool Completed, int? Rating);
