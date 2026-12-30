using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

// A location search an explorer ran, kept for analytics and never changed afterwards. The part of the
// title and the transport modes are not kept as values; only whether a title was used.
public sealed class LocationSearch : AggregateRoot
{
    public Guid ExplorerId { get; private set; }
    public SearchArea Area { get; private set; }
    public DateTime SearchedAt { get; private set; }
    public List<TourDifficulty> Difficulties { get; private set; }
    public List<string> Tags { get; private set; }
    public PriceRange? PriceRange { get; private set; }
    public int ResultCount { get; private set; }
    public bool UsedTitle { get; private set; }

    private LocationSearch()
    {
        Area = null!;
        Difficulties = null!;
        Tags = null!;
    }

    public LocationSearch(
        Guid explorerId,
        SearchArea? area,
        DateTime searchedAt,
        List<TourDifficulty> difficulties,
        List<string> tags,
        PriceRange? priceRange,
        int resultCount,
        bool usedTitle)
        : base(Guid.NewGuid())
    {
        if (area is null)
        {
            throw new DomainException("A location search requires a search area.");
        }
        if (resultCount < 0)
        {
            throw new DomainException("A result count cannot be negative.");
        }

        ExplorerId = explorerId;
        Area = area;
        SearchedAt = searchedAt;
        Difficulties = difficulties ?? [];
        Tags = tags ?? [];
        PriceRange = priceRange;
        ResultCount = resultCount;
        UsedTitle = usedTitle;
    }

    // Compares only what is kept; the order of the chosen difficulties and tags does not matter.
    public bool IsSameAs(LocationSearch other)
    {
        return Area == other.Area
            && PriceRange == other.PriceRange
            && UsedTitle == other.UsedTitle
            && Difficulties.ToHashSet().SetEquals(other.Difficulties)
            && Tags.ToHashSet().SetEquals(other.Tags);
    }

    // An explorer who types a part of the title looks for a tour they already know, so the search says
    // nothing about the demand for its area.
    public bool IsSearchForSpecificTour()
    {
        return UsedTitle;
    }
}
