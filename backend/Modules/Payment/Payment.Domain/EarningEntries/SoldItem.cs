namespace Payment.Domain.EarningEntries;

// One paid cart line: its full price, its price after the product discount, and the discount that lowered it.
public sealed record SoldItem(Guid EntityId, Guid AuthorId, int FullPrice, int Price, Guid? DiscountId);
