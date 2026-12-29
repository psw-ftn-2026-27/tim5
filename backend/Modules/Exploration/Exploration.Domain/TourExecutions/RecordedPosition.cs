using Exploration.Domain.Tours;

namespace Exploration.Domain.TourExecutions;

public sealed record RecordedPosition
{
    public Location Location { get; private init; }
    public DateTime RecordedAt { get; private init; }

    private RecordedPosition()
    {
        Location = null!;
    }

    // The location is copied, because the same instance may already be stored elsewhere, such as
    // the execution's start position, and EF Core cannot store one owned instance twice.
    public RecordedPosition(Location location, DateTime recordedAt)
    {
        Location = location with { };
        RecordedAt = recordedAt;
    }
}
