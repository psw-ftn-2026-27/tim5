using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed class DiscountOverlap
{
    public void EnsureNoOverlap(Discount discount, IReadOnlyList<Product> products, IReadOnlyList<Discount> otherDiscounts)
    {
        foreach (var other in otherDiscounts)
        {
            if (other.Id == discount.Id || !discount.Period.Overlaps(other.GetActualPeriod()))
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
}
