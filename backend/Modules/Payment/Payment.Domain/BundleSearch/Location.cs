using Shared.Domain.Exceptions;

namespace Payment.Domain.BundleSearch;

public sealed record Location
{
    private const double EarthRadiusKm = 6371;

    public double Latitude { get; }
    public double Longitude { get; }

    public Location(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90)
        {
            throw new DomainException("A latitude must be between -90 and 90.");
        }

        if (longitude < -180 || longitude > 180)
        {
            throw new DomainException("A longitude must be between -180 and 180.");
        }

        Latitude = latitude;
        Longitude = longitude;
    }

    // The great-circle distance by the haversine formula, which treats the Earth as a sphere.
    public double DistanceTo(Location other)
    {
        var latitudeDelta = ToRadians(other.Latitude - Latitude);
        var longitudeDelta = ToRadians(other.Longitude - Longitude);
        var a = Math.Pow(Math.Sin(latitudeDelta / 2), 2)
            + Math.Cos(ToRadians(Latitude)) * Math.Cos(ToRadians(other.Latitude)) * Math.Pow(Math.Sin(longitudeDelta / 2), 2);

        return EarthRadiusKm * 2 * Math.Asin(Math.Sqrt(a));
    }

    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }
}
