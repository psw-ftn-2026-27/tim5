namespace Payment.Application.Products;

public sealed record ProductPriceReadItemDto(
    Guid EntityId,
    string Name,
    int FullPrice,
    IReadOnlyList<DiscountTermsReadItemDto> Discounts);
