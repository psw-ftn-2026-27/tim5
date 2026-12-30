using Exploration.Domain.LocationSearches;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.Tours;

// The searches must cover the whole zone in the period.
public static class TourFromZoneCreator
{
    public static Tour Create(
        Zone zone,
        Period period,
        IReadOnlyCollection<LocationSearch> searches,
        Guid authorId,
        string name,
        string description,
        TourDifficulty difficulty,
        List<string> tags,
        GroupSize groupSize)
    {
        if (!DemandAnalysis.IsZoneHighlighted(zone, period, searches))
        {
            throw new DomainException("A tour can be created only from a zone highlighted in the chosen period.");
        }

        return new Tour(authorId, name, description, difficulty, tags, groupSize, zone);
    }
}
