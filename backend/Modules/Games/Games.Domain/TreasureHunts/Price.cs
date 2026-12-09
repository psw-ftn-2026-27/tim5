using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHunts;

// Not stored in the hunt: the amount of a paid hunt is handed over to Payment on publishing.
public sealed record Price
{
    public bool IsFree { get; private init; }
    public int Amount { get; private init; }

    public Price(bool isFree, int amount)
    {
        if (isFree && amount != 0)
        {
            throw new DomainException("A free price cannot have an amount.");
        }
        if (!isFree && amount <= 0)
        {
            throw new DomainException("A paid price requires an amount greater than 0.");
        }

        IsFree = isFree;
        Amount = amount;
    }
}
