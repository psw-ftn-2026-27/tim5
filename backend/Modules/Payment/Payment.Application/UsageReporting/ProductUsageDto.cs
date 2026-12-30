namespace Payment.Application.UsageReporting;

// AverageRating is set only where Exploration returned ratings, so only for a rated tour.
public sealed record ProductUsageDto(
    Guid ProductId,
    string Name,
    int Price,
    int BuyerCount,
    decimal StartedPercentage,
    decimal CompletedPercentage,
    decimal? AverageRating);
