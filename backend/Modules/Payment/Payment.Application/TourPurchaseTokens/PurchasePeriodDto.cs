namespace Payment.Application.TourPurchaseTokens;

// The purchases of one product from the first day through the last one, both days included.
public sealed record PurchasePeriodDto(Guid EntityId, DateOnly From, DateOnly To);
