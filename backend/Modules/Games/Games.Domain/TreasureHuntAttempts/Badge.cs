using Shared.Domain.Exceptions;

namespace Games.Domain.TreasureHuntAttempts;

// Only the place and the time are stored: the badge's name and image are derived from the place and the hunt's name.
public sealed record Badge
{
    public int Place { get; private init; }
    public DateTime AwardedAt { get; private init; }

    private Badge() { }

    public Badge(int place, DateTime awardedAt)
    {
        if (place < 1 || place > 3)
        {
            throw new DomainException("A badge is awarded only for places 1 to 3.");
        }

        Place = place;
        AwardedAt = awardedAt;
    }
}
