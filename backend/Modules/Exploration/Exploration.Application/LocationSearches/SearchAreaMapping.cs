using Exploration.Application.TourBrowsing;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Application.LocationSearches;

public static class SearchAreaMapping
{
    // A chosen point builds the area, which rejects a radius that is missing or out of range.
    public static SearchArea? ToSearchArea(TourSearchCriteriaDto criteria)
    {
        if (criteria.Latitude is null || criteria.Longitude is null)
        {
            return null;
        }

        return new SearchArea(new Location(criteria.Latitude.Value, criteria.Longitude.Value), criteria.RadiusInKm ?? 0);
    }
}
