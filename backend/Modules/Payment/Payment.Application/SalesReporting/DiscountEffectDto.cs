namespace Payment.Application.SalesReporting;

public sealed record DiscountEffectDto(
    Guid DiscountId,
    int Percentage,
    DateOnly StartDate,
    DateOnly EndDate,
    int AuthorShareReduction,
    int SalesCount);
