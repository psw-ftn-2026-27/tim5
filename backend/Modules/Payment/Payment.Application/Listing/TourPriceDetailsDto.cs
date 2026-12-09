namespace Payment.Application.Listing;

public sealed record TourPriceDetailsDto(int FullPrice, int? DiscountedPrice, int? DiscountPercentage);
