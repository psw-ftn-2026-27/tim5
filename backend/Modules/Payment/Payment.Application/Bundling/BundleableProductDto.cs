namespace Payment.Application.Bundling;

public sealed record BundleableProductDto(Guid ProductId, string Name, int Price);
