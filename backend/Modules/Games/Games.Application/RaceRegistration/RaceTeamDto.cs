namespace Games.Application.RaceRegistration;

// Every explorer sees the team and its members; the code is filled in only for the team of the player asking.
// IsExcluded is set once the race has started without the team, because it had too few members.
public sealed record RaceTeamDto(Guid Id, string Name, string? Code, Guid CaptainId, bool IsExcluded, List<TeamMemberDto> Members);
