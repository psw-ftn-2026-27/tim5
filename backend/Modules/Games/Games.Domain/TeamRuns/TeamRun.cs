using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.TeamRuns;

// One aggregate per team taking part in a race, so that one team solving a step does not change
// the same aggregate as the other teams. It refers to the race, the team and the hunt by ID only.
// There is no deadline for the next step: the only deadline is the end of the race.
public sealed class TeamRun : AggregateRoot
{
    private readonly List<Guid> _memberIds = [];
    // Only the points of the active location challenge; emptied when the next challenge becomes active.
    private readonly List<Guid> _discoveredPointIds = [];
    private readonly List<SolvedStep> _steps = [];

    public Guid RaceId { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid HuntId { get; private set; }
    // The team's members at the moment the race started.
    public IReadOnlyList<Guid> MemberIds => _memberIds;
    // 0 means the quiz is active; n means the location challenge with order number n is active.
    public int SolvedChallengeCount { get; private set; }
    // The radius of the active location challenge's area; empty while the quiz is active.
    public double? AreaRadius { get; private set; }
    public IReadOnlyList<Guid> DiscoveredPointIds => _discoveredPointIds;
    public IReadOnlyList<SolvedStep> Steps => _steps;
    // Empty until the team solves the last location challenge.
    public DateTime? ArrivedAt { get; private set; }
    // Both empty until the race finishes; the badge only for the first three places.
    public int? Place { get; private set; }
    public RaceBadge? Badge { get; private set; }

    public DateTime? LastSolvedAt => _steps.Count == 0 ? null : _steps[^1].SolvedAt;

    private TeamRun() { }

    // Created only by RaceStarter, for a team that takes part in a race that has started.
    internal TeamRun(Guid raceId, Guid teamId, Guid huntId, IEnumerable<Guid> memberIds)
        : base(Guid.NewGuid())
    {
        RaceId = raceId;
        TeamId = teamId;
        HuntId = huntId;
        _memberIds.AddRange(memberIds);
    }

    // Called by RaceQuizSolver only for a solved quiz. The first location challenge becomes active for the whole team.
    public void SolveQuiz(Guid userId, double areaRadius, DateTime now)
    {
        EnsureMember(userId);
        if (SolvedChallengeCount > 0)
        {
            throw new DomainException("Your team has already solved the quiz of this race.");
        }

        _steps.Add(new SolvedStep(1, userId, now));
        SolvedChallengeCount++;
        AreaRadius = areaRadius;
    }

    // Called by RaceLocationChecker, which decides which point of the active challenge is discovered.
    // nextAreaRadius is empty when the active challenge is the last one: solving it brings the team to the treasure.
    public void DiscoverPoint(Guid userId, Guid pointId, int pointCount, double? nextAreaRadius, DateTime now)
    {
        EnsureMember(userId);
        if (ArrivedAt is not null)
        {
            throw new DomainException("Your team has already reached the treasure.");
        }

        _discoveredPointIds.Add(pointId);
        if (_discoveredPointIds.Count < pointCount)
        {
            return;
        }

        _steps.Add(new SolvedStep(SolvedChallengeCount + 1, userId, now));
        if (nextAreaRadius is null)
        {
            ArrivedAt = now;
            return;
        }

        SolvedChallengeCount++;
        AreaRadius = nextAreaRadius;
        _discoveredPointIds.Clear();
    }

    // Called by RaceFinisher, which decides the place from the ranking of all the race's teams.
    public void AwardPlace(int place, RaceBadge? badge)
    {
        if (Place is not null)
        {
            throw new DomainException("This team already has its place in the race.");
        }
        if (place < 1)
        {
            throw new DomainException("A place in the race starts from 1.");
        }

        Place = place;
        Badge = badge;
    }

    private void EnsureMember(Guid userId)
    {
        if (!_memberIds.Contains(userId))
        {
            throw new DomainException("Only a member of the team can solve its steps.");
        }
    }
}
