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
}
