namespace Payment.Application.Shopping;

// For a bundle, Price is the price for this buyer, and BasePrice and OwnedDeduction show how it was reached.
// Both are null for an item that is not a bundle.
public sealed record OrderItemDto(Guid EntityId, string Name, int Price, int? BasePrice, int? OwnedDeduction);
