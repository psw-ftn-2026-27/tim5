using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed record DiscountPercentage
{
    public int Value { get; private init; }

    private DiscountPercentage() { }

    public DiscountPercentage(int value)
    {
        if (value is < 1 or > 99)
        {
            throw new DomainException("A discount must be a whole percentage from 1 to 99.");
        }

        Value = value;
    }

    // The discount amount is rounded down to a whole EC, the same way as a coupon's.
    public Price ApplyTo(Price fullPrice)
    {
        var discountAmount = (int)Math.Floor(fullPrice.Value * Value / 100m);
        return new Price(fullPrice.Value - discountAmount);
    }
}
