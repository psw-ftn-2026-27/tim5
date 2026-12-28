using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.HuntRaces;

public sealed class RaceTeam : Entity
{
    public const int MaxMembers = 4;
    private const int CodeLength = 8;

    private readonly List<TeamMember> _members = [];

    public string Name { get; private set; }
    // Given once, when the team is registered, and never changed, so a code a captain has sent keeps working.
    public string Code { get; private set; }
    public Guid CaptainId { get; private set; }
    public IReadOnlyList<TeamMember> Members => _members;
    // Set when the race starts for a team with too few members; such a team does not take part in the race.
    public bool IsExcluded { get; private set; }

    private RaceTeam()
    {
        Name = null!;
        Code = null!;
    }

    // Created only through HuntRace, which checks the race and its other teams.
    internal RaceTeam(string name, Guid captainId, DateTime now)
        : base(Guid.NewGuid())
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A team requires a name.");
        }

        Name = name;
        Code = Guid.NewGuid().ToString("N")[..CodeLength].ToUpperInvariant();
        CaptainId = captainId;
        _members.Add(new TeamMember(captainId, now));
    }

    internal bool HasMember(Guid userId)
    {
        return _members.Any(member => member.UserId == userId);
    }

    internal void AddMember(Guid userId, DateTime now)
    {
        if (_members.Count >= MaxMembers)
        {
            throw new DomainException($"A team has at most {MaxMembers} members.");
        }

        _members.Add(new TeamMember(userId, now));
    }

    internal void Exclude()
    {
        IsExcluded = true;
    }

    // The member who joined the earliest becomes captain when the captain leaves; the code stays the same.
    internal void RemoveMember(Guid userId)
    {
        _members.RemoveAll(member => member.UserId == userId);
        if (CaptainId == userId && _members.Count > 0)
        {
            CaptainId = _members.MinBy(member => member.JoinedAt)!.UserId;
        }
    }
}
