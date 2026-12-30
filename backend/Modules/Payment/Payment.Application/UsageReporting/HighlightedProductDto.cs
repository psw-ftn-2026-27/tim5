namespace Payment.Application.UsageReporting;

public sealed record HighlightedProductDto(Guid ProductId, string Name, int BuyerCount, decimal NotStartedPercentage);
