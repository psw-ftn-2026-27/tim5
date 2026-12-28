namespace Games.Domain.HuntRaces;

// A member is the player and the time they joined; the time decides who becomes captain when the captain leaves.
public sealed record TeamMember
{
    public Guid UserId { get; private init; }
    public DateTime JoinedAt { get; private init; }

    private TeamMember() { }

    // Created only through RaceTeam, which checks the team's size.
    internal TeamMember(Guid userId, DateTime joinedAt)
    {
        UserId = userId;
        JoinedAt = joinedAt;
    }
}
