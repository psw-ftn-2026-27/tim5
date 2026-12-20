using Payment.Domain.Discounts;

namespace Payment.Application.Discounting;

public sealed record DiscountDto(
    Guid Id,
    IReadOnlyList<DiscountProductDto> Products,
    int Percentage,
    DateOnly StartDate,
    DateOnly EndDate,
    DiscountState State);
