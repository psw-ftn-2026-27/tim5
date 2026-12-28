using Shared.Domain.Exceptions;

namespace Games.Domain.HuntRaces;

public sealed record RaceSchedule
{
    private const int MinDurationInMinutes = 60;
    private const int MaxDurationInMinutes = 180;

    public DateTime StartsAt { get; private init; }
    public int DurationInMinutes { get; private init; }
    public DateTime EndsAt => StartsAt.AddMinutes(DurationInMinutes);

    private RaceSchedule() { }

    public RaceSchedule(DateTime startsAt, int durationInMinutes)
    {
        if (durationInMinutes < MinDurationInMinutes || durationInMinutes > MaxDurationInMinutes)
        {
            throw new DomainException($"A race lasts from {MinDurationInMinutes} to {MaxDurationInMinutes} minutes.");
        }

        StartsAt = startsAt;
        DurationInMinutes = durationInMinutes;
    }

    // A race that starts exactly when the other one ends does not overlap it.
    public bool Overlaps(RaceSchedule other)
    {
        return StartsAt < other.EndsAt && other.StartsAt < EndsAt;
    }
}
