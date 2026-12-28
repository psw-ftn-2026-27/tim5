using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.HuntRaces;

// Refers to its treasure hunt by ID only, so that registering a team does not change the hunt.
// The teams are inside the race, because a unique name, the number of teams and one team per player
// are checked against all the race's teams at once.
public sealed class HuntRace : AggregateRoot
{
    private const int MinTeams = 2;
    private const int MaxTeamsLimit = 10;
    private const int MinMembersToTakePart = 2;

    private readonly List<RaceTeam> _teams = [];

    public Guid HuntId { get; private set; }
    public string Name { get; private set; }
    public RaceSchedule Schedule { get; private set; }
    public int MaxTeams { get; private set; }
    public RaceStatus Status { get; private set; }
    public IReadOnlyList<RaceTeam> Teams => _teams;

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
        if (maxTeams < _teams.Count)
        {
            throw new DomainException("A race cannot allow fewer teams than are already registered.");
        }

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

    // The start and finish jobs may run late or more than once, so RaceStarter and RaceFinisher ask these first.
    public bool IsDueToStart(DateTime now)
    {
        return Status == RaceStatus.Scheduled && now >= Schedule.StartsAt;
    }

    public bool IsDueToFinish(DateTime now)
    {
        return Status == RaceStatus.Running && now >= Schedule.EndsAt;
    }

    // Called by RaceStarter, which checks the hunt. A team with fewer than 2 members does not take part,
    // and a race in which fewer than 2 teams take part is cancelled.
    public void Start(DateTime now)
    {
        if (!IsDueToStart(now))
        {
            throw new DomainException("Only a scheduled race whose start has come can be started.");
        }

        foreach (var team in _teams.Where(team => team.Members.Count < MinMembersToTakePart))
        {
            team.Exclude();
        }
        if (_teams.Count(team => !team.IsExcluded) < MinTeams)
        {
            Status = RaceStatus.Cancelled;
            return;
        }

        Status = RaceStatus.Running;
    }

    // Called by RaceFinisher, which ranks the teams. A race finishes only once its duration has passed.
    public void Finish(DateTime now)
    {
        if (!IsDueToFinish(now))
        {
            throw new DomainException("Only a running race whose time is up can be finished.");
        }

        Status = RaceStatus.Finished;
    }

    // Called by RaceEntry, which checks the player's solo attempts of the hunt.
    public void RegisterTeam(Guid userId, string name, DateTime now)
    {
        EnsureScheduled("A team can be registered only while the race is scheduled.");
        if (_teams.Any(team => string.Equals(team.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DomainException("Another team of this race already has that name.");
        }
        if (_teams.Count >= MaxTeams)
        {
            throw new DomainException("The race already has as many teams as it allows.");
        }
        EnsureNotInTeam(userId);

        _teams.Add(new RaceTeam(name, userId, now));
    }

    // Called by RaceEntry, which checks the player's solo attempts of the hunt.
    public void JoinTeam(string code, Guid userId, DateTime now)
    {
        EnsureScheduled("A team can be joined only while the race is scheduled.");
        var team = _teams.FirstOrDefault(team => team.Code == code);
        if (team is null)
        {
            throw new NotFoundException("No team of this race has that code.");
        }
        EnsureNotInTeam(userId);

        team.AddMember(userId, now);
    }

    // A team that its last member leaves is removed from the race.
    public void LeaveTeam(Guid userId)
    {
        EnsureScheduled("A team can be left only while the race is scheduled.");
        var team = _teams.FirstOrDefault(team => team.HasMember(userId));
        if (team is null)
        {
            throw new NotFoundException("You are not in a team of this race.");
        }

        team.RemoveMember(userId);
        if (team.Members.Count == 0)
        {
            _teams.Remove(team);
        }
    }

    private void EnsureScheduled(string message)
    {
        if (Status != RaceStatus.Scheduled)
        {
            throw new DomainException(message);
        }
    }

    private void EnsureNotInTeam(Guid userId)
    {
        if (_teams.Any(team => team.HasMember(userId)))
        {
            throw new DomainException("You are already in a team of this race.");
        }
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
