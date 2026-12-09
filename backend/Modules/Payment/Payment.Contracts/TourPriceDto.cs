namespace Payment.Contracts;

public sealed record TourPriceDto(int FullPrice, int? DiscountedPrice, int? DiscountPercentage);
