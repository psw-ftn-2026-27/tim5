namespace Payment.Application.Products;

public sealed record ProductPriceReadItemDto(
    Guid EntityId,
    string Name,
    Guid OwnerId,
    int FullPrice,
    IReadOnlyList<DiscountTermsReadItemDto> Discounts);
