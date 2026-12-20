namespace Payment.Application.Shopping;

public sealed record ProductDto(string Name, int Price, int? DiscountedPrice, int? DiscountPercentage);
