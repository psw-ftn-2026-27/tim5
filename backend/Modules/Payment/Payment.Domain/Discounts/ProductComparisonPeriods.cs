namespace Payment.Domain.Discounts;

public sealed record ProductComparisonPeriods(Guid ProductId, DateRange Before, DateRange During)
{
    public bool IsBeforeShorter => Before.Days < During.Days;
}
