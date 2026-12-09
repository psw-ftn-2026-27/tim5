using Payment.Domain.Products;

namespace Payment.Domain.Bundles;

public sealed record BundleProduct(Guid ProductId, Guid OwnerId, Price Price, bool IsUnavailable, bool IsBundle);
