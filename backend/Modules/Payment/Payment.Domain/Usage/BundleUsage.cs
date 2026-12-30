namespace Payment.Domain.Usage;

public sealed record BundleUsage(Guid BundleId, int BuyerCount, int CompletedAllCount, int CompletedSomeCount, int CompletedNoneCount);
