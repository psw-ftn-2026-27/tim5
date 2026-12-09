namespace Payment.Application.Discounting;

public sealed record SaveDiscountDto(List<Guid> ProductIds, int Percentage, DateOnly StartDate, DateOnly EndDate);
