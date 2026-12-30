using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

// The circle a location search covers: a point and a radius in kilometres.
public sealed record SearchArea
{
    public Location Center { get; private init; }
    public double RadiusInKm { get; private init; }

    private SearchArea()
    {
        Center = null!;
    }

    public SearchArea(Location center, double radiusInKm)
    {
        if (center is null)
        {
            throw new DomainException("A search area requires a center.");
        }
        if (radiusInKm <= 0)
        {
            throw new DomainException("A search radius must be greater than 0 km.");
        }

        Center = center;
        RadiusInKm = radiusInKm;
    }
}
