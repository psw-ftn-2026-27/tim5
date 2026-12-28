using Shared.Domain.Exceptions;

namespace Payment.Domain.PlatformCommissions;

public sealed record CommissionPercentage
{
    public int Value { get; private init; }

    private CommissionPercentage() { }

    public CommissionPercentage(int value)
    {
        if (value is < 0 or > 50)
        {
            throw new DomainException("A commission must be a whole percentage from 0 to 50.");
        }

        Value = value;
    }
}
