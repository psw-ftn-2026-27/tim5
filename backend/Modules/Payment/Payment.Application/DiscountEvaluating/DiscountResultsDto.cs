namespace Payment.Application.DiscountEvaluating;

public sealed record DiscountResultsDto(
    int Percentage,
    DateOnly StartDate,
    DateOnly EndDate,
    bool EndedEarly,
    IReadOnlyList<DiscountProductResultDto> Products,
    int TotalSalesBefore,
    int TotalSalesDuring,
    bool IsIncomplete);
