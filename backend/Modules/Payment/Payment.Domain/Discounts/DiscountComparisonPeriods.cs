using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed class DiscountComparisonPeriods
{
    public IReadOnlyList<ProductComparisonPeriods> GetPeriods(
        Discount discount,
        IReadOnlyList<Discount> otherDiscounts,
        IReadOnlyDictionary<Guid, DateOnly?> listedAtByProduct,
        DateOnly today)
    {
        if (discount.GetState(today) != DiscountState.Ended)
        {
            throw new DomainException("Only an ended discount can be compared.");
        }

        var during = discount.GetActualPeriod();
        return discount.ProductIds
            .Select(productId => new ProductComparisonPeriods(
                productId,
                GetPeriodBefore(discount, during, productId, otherDiscounts, listedAtByProduct[productId]),
                during))
            .ToList();
    }

    // The period before ends the day before the discount starts and has as many days as the
    // discount actually lasted, unless the product was listed later or had another discount
    // that actually ended later; then it starts from the later of those days.
    private static DateRange GetPeriodBefore(
        Discount discount,
        DateRange during,
        Guid productId,
        IReadOnlyList<Discount> otherDiscounts,
        DateOnly? listedAt)
    {
        var start = during.Start.AddDays(-during.Days);

        if (listedAt is DateOnly listedOn && listedOn > start)
        {
            start = listedOn;
        }

        foreach (var other in otherDiscounts)
        {
            if (other.Id == discount.Id || !other.ProductIds.Contains(productId))
            {
                continue;
            }

            var otherEnd = other.GetActualPeriod().End;
            if (otherEnd < during.Start && otherEnd.AddDays(1) > start)
            {
                start = otherEnd.AddDays(1);
            }
        }

        return new DateRange(start, during.Start.AddDays(-1));
    }
}
