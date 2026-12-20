using Payment.Domain.Products;

namespace Payment.Domain.Discounts;

public sealed record DiscountProduct(Guid ProductId, Guid OwnerId, Price Price);
