namespace Payment.Application.UsageReporting;

// One tourist who acquired a product or bought a bundle.
public sealed record BuyerReadItemDto(Guid ItemId, Guid TouristId);
