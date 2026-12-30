namespace Payment.Domain.Usage;

// The percentages are relative to the buyers of the product.
public sealed record ProductUsage(
    Guid EntityId,
    int BuyerCount,
    decimal StartedPercentage,
    decimal CompletedPercentage,
    decimal? AverageRating)
{
    public decimal NotStartedPercentage => 100 - StartedPercentage;
}
