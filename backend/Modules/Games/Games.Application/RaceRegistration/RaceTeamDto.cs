namespace Games.Application.RaceRegistration;

// Every explorer sees the team and its members; the code is filled in only for the team of the player asking.
public sealed record RaceTeamDto(Guid Id, string Name, string? Code, Guid CaptainId, List<TeamMemberDto> Members);
