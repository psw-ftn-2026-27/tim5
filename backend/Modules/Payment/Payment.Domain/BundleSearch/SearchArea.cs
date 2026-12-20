using Shared.Domain.Exceptions;

namespace Payment.Domain.BundleSearch;

public sealed record SearchArea
{
    public Location Center { get; }
    public double RadiusKm { get; }

    public SearchArea(Location center, double radiusKm)
    {
        if (radiusKm <= 0)
        {
            throw new DomainException("A search radius must be greater than zero.");
        }

        Center = center;
        RadiusKm = radiusKm;
    }

    public bool Contains(Location location)
    {
        return Center.DistanceTo(location) <= RadiusKm;
    }
}
