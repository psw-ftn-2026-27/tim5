namespace Payment.Application.DiscountEvaluating;

public sealed record DiscountProductResultDto(
    Guid ProductId,
    string Name,
    int SalesBefore,
    int DaysBefore,
    int SalesDuring,
    int DaysDuring,
    bool IsBeforeShorter);
