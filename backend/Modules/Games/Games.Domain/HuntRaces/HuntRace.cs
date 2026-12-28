using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.HuntRaces;

// Refers to its treasure hunt by ID only, so that registering a team later does not change the hunt.
public sealed class HuntRace : AggregateRoot
{
    private const int MinTeams = 2;
    private const int MaxTeamsLimit = 10;

    public Guid HuntId { get; private set; }
    public string Name { get; private set; }
    public RaceSchedule Schedule { get; private set; }
    public int MaxTeams { get; private set; }
    public RaceStatus Status { get; private set; }

    private HuntRace()
    {
        Name = null!;
        Schedule = null!;
    }

    // Created only by RaceScheduler, which checks the hunt and the hunt's other races.
    internal HuntRace(Guid huntId, string name, RaceSchedule schedule, int maxTeams)
        : base(Guid.NewGuid())
    {
        Validate(name, maxTeams);

        HuntId = huntId;
        Name = name;
        Schedule = schedule;
        MaxTeams = maxTeams;
        Status = RaceStatus.Scheduled;
    }

    // Teams do not exist yet, so the number of registered teams cannot limit MaxTeams here.
    public void Change(string name, RaceSchedule schedule, int maxTeams, DateTime now)
    {
        if (Status != RaceStatus.Scheduled)
        {
            throw new DomainException("Only a scheduled race can be changed.");
        }
        if (schedule.StartsAt <= now)
        {
            throw new DomainException("A race must start in the future.");
        }
        Validate(name, maxTeams);

        Name = name;
        Schedule = schedule;
        MaxTeams = maxTeams;
    }

    public void Cancel()
    {
        if (Status != RaceStatus.Scheduled)
        {
            throw new DomainException("Only a scheduled race can be cancelled.");
        }

        Status = RaceStatus.Cancelled;
    }

    private static void Validate(string name, int maxTeams)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A race requires a name.");
        }
        if (maxTeams < MinTeams || maxTeams > MaxTeamsLimit)
        {
            throw new DomainException($"A race allows from {MinTeams} to {MaxTeamsLimit} teams.");
        }
    }
}
