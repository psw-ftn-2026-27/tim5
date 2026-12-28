using Shared.Domain.Exceptions;

namespace Games.Domain.TeamRuns;

// Separate from the badge of a solo attempt: it carries the hunt's name, because a hunt may have many races.
public sealed record RaceBadge
{
    public string HuntName { get; private init; }
    public int Place { get; private init; }
    public DateTime AwardedAt { get; private init; }

    private RaceBadge()
    {
        HuntName = null!;
    }

    public RaceBadge(string huntName, int place, DateTime awardedAt)
    {
        if (string.IsNullOrWhiteSpace(huntName))
        {
            throw new DomainException("A race badge requires the name of the treasure hunt.");
        }
        if (place < 1 || place > 3)
        {
            throw new DomainException("A race badge is awarded only for places 1 to 3.");
        }

        HuntName = huntName;
        Place = place;
        AwardedAt = awardedAt;
    }
}
