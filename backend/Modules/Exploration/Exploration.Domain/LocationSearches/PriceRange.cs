namespace Exploration.Domain.LocationSearches;

// The price range of a location search; either end may be left open.
public sealed record PriceRange
{
    public int? Min { get; private init; }
    public int? Max { get; private init; }

    private PriceRange() { }

    public PriceRange(int? min, int? max)
    {
        Min = min;
        Max = max;
    }
}
