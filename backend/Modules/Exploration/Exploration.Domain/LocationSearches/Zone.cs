using Exploration.Domain.Tours;

namespace Exploration.Domain.LocationSearches;

// A square of the fixed grid, about 1 km² in size. The origin and the size must never change, because
// saved references to a zone depend on them.
public sealed record Zone(int Row, int Column)
{
    private const double OriginLatitude = 0;
    private const double OriginLongitude = 0;
    private const double HeightInDegrees = 0.009;
    private const double WidthInDegrees = 0.0127;

    // A point on the edge between two zones belongs to the northern or the eastern one.
    public static Zone Containing(Location location)
    {
        return new Zone(
            IndexOf(location.Latitude, OriginLatitude, HeightInDegrees),
            IndexOf(location.Longitude, OriginLongitude, WidthInDegrees));
    }

    public GeoBounds Bounds()
    {
        return new GeoBounds(
            EdgeAt(Row, OriginLatitude, HeightInDegrees),
            EdgeAt(Row + 1, OriginLatitude, HeightInDegrees),
            EdgeAt(Column, OriginLongitude, WidthInDegrees),
            EdgeAt(Column + 1, OriginLongitude, WidthInDegrees));
    }

    // Division may round a point next to an edge into the neighbouring zone, so the edges have the final
    // word; a point is then always inside the bounds of its zone.
    private static int IndexOf(double coordinate, double origin, double size)
    {
        var index = (int)Math.Floor((coordinate - origin) / size);
        if (coordinate < EdgeAt(index, origin, size))
        {
            return index - 1;
        }
        if (coordinate >= EdgeAt(index + 1, origin, size))
        {
            return index + 1;
        }

        return index;
    }

    private static double EdgeAt(int index, double origin, double size)
    {
        return origin + index * size;
    }
}
