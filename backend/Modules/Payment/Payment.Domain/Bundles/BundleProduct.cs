using Payment.Domain.Products;

namespace Payment.Domain.Bundles;

public sealed record BundleProduct(Guid ProductId, string Name, Guid OwnerId, Price Price, bool IsUnavailable, bool IsBundle);
