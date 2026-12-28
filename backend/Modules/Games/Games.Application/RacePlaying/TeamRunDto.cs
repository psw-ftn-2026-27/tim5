namespace Games.Application.RacePlaying;

public sealed record TeamRunDto(
    Guid TeamId,
    string TeamName,
    int Place,
    DateTime? ArrivedAt,
    List<Guid> MemberIds,
    List<SolvedStepDto> Steps);
