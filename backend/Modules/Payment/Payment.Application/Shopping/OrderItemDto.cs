namespace Payment.Application.Shopping;

// For a bundle, Price is the price for this buyer, and BasePrice and OwnedDeduction show how it was reached.
// Both are null for an item that is not a bundle; a bundle has no DiscountedPrice.
public sealed record OrderItemDto(
    Guid EntityId,
    string Name,
    int Price,
    int? DiscountedPrice,
    int? DiscountPercentage,
    int? BasePrice,
    int? OwnedDeduction);
