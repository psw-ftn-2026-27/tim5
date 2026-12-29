namespace Payment.Application.SalesReporting;

public sealed record DailyEarningsDto(DateOnly Date, int Earnings);
