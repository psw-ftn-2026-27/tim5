namespace Payment.Application.Bundling;

public sealed record SaveBundleDto(string Name, int Price, List<Guid> ProductIds);
