namespace Games.Application.RacePlaying;

// The times are in minutes. AverageStepMinutes is empty for a team without a solved step, and GapToWinnerMinutes
// for a team that did not reach the treasure or when the winner did not reach it.
public sealed record TeamResultDto(
    Guid TeamId,
    string TeamName,
    int Place,
    DateTime? ArrivedAt,
    int SolvedStepCount,
    double? AverageStepMinutes,
    double? GapToWinnerMinutes,
    List<MemberStepsDto> Members);
