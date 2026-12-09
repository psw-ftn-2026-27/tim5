namespace Payment.Application.Discounting;

public sealed record DiscountReadItemDto(
    Guid Id,
    IReadOnlyList<DiscountProductDto> Products,
    int Percentage,
    DateOnly StartDate,
    DateOnly EndDate,
    DateTime? EndedEarlyAt);
