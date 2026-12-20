namespace Payment.Application.Discounting;

public sealed record DiscountableProductDto(Guid ProductId, string Name, int Price);
