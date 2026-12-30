namespace Payment.Application.UsageReporting;

public sealed record BundleUsageDto(
    Guid BundleId,
    string Name,
    int BuyerCount,
    int CompletedAllCount,
    int CompletedSomeCount,
    int CompletedNoneCount);
