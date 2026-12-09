using Payment.Domain.Products;

namespace Payment.Domain.Bundles;

public sealed record BundleProduct(Guid ProductId, Guid OwnerId, Price Price, bool IsArchived, bool IsBundle);
