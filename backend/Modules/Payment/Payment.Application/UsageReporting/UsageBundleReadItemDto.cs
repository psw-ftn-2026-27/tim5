namespace Payment.Application.UsageReporting;

public sealed record UsageBundleReadItemDto(Guid BundleId, string Name, IReadOnlyList<Guid> ProductIds);
