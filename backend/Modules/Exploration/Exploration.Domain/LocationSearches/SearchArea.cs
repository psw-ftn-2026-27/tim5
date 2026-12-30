using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

// The circle a location search covers: a point and a radius in kilometres.
public sealed record SearchArea
{
    private const double MaxRadiusInKm = 100;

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
        if (radiusInKm > MaxRadiusInKm)
        {
            throw new DomainException($"A search radius cannot be greater than {MaxRadiusInKm} km.");
        }

        Center = center;
        RadiusInKm = radiusInKm;
    }

    // The boundary of the circle belongs to it.
    public bool Contains(Location location)
    {
        return Center.DistanceTo(location) / 1000 <= RadiusInKm;
    }

    // The nearest point of the zone is the center moved to the closest edge of the square, or the center
    // itself when it is inside. Treating the square as flat is precise enough for circles of this size.
    public bool Overlaps(Zone zone)
    {
        var bounds = zone.Bounds();
        var nearest = new Location(
            Math.Clamp(Center.Latitude, Math.Max(bounds.MinLatitude, -90), Math.Min(bounds.MaxLatitude, 90)),
            Math.Clamp(Center.Longitude, Math.Max(bounds.MinLongitude, -180), Math.Min(bounds.MaxLongitude, 180)));

        return Contains(nearest);
    }

    // From the zone in the south-western corner of the circle to the one in its north-eastern corner.
    public GeoBounds ZoneBounds()
    {
        var angularRadius = RadiusInKm * 1000 / Location.EarthRadiusInMeters;
        var south = Math.Max(Center.Latitude - ToDegrees(angularRadius), -90);
        var north = Math.Min(Center.Latitude + ToDegrees(angularRadius), 90);

        // Meridians converge towards the poles, so the same radius covers more degrees of longitude there.
        var longitudeReach = ToDegrees(Math.Asin(Math.Min(Math.Sin(angularRadius) / Math.Cos(ToRadians(Center.Latitude)), 1)));
        var west = Center.Longitude - longitudeReach;
        var east = Center.Longitude + longitudeReach;

        // A circle that reaches a pole or crosses the 180th meridian has points at both ends of the map.
        if (south == -90 || north == 90 || west < -180 || east > 180)
        {
            west = -180;
            east = 180;
        }

        var southWest = Zone.Containing(new Location(south, west)).Bounds();
        var northEast = Zone.Containing(new Location(north, east)).Bounds();
        return new GeoBounds(southWest.MinLatitude, northEast.MaxLatitude, southWest.MinLongitude, northEast.MaxLongitude);
    }

    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }

    private static double ToDegrees(double radians)
    {
        return radians * 180 / Math.PI;
    }
}
