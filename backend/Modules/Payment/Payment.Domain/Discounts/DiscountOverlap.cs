using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed class DiscountOverlap
{
    public void EnsureNoOverlap(Discount discount, IReadOnlyList<Product> products, IReadOnlyList<Discount> otherDiscounts)
    {
        foreach (var other in otherDiscounts)
        {
            if (other.Id == discount.Id || !GetActualPeriod(other).Overlaps(discount.Period))
            {
                continue;
            }

            var conflictingIds = discount.ProductIds.Intersect(other.ProductIds).ToList();
            if (conflictingIds.Count > 0)
            {
                var name = products.First(product => product.EntityId == conflictingIds[0]).Name;
                throw new DomainException($"The product {name} is already in a discount with an overlapping period.");
            }
        }
    }

    // A discount ended early lasts from its start through the day it was ended, that day included.
    private static DiscountPeriod GetActualPeriod(Discount discount)
    {
        return discount.EndedEarlyAt is DateTime endedEarlyAt
            ? new DiscountPeriod(discount.Period.StartDate, DateOnly.FromDateTime(endedEarlyAt))
            : discount.Period;
    }
}
