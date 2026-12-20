namespace Payment.Application.Products;

public sealed record DiscountTermsReadItemDto(
    int Percentage,
    DateOnly StartDate,
    DateOnly EndDate,
    DateTime? EndedEarlyAt);
