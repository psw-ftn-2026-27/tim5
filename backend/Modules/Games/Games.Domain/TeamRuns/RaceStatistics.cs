namespace Games.Domain.TeamRuns;

public static class RaceStatistics
{
    // The places were given by RaceFinisher when the race finished, so the teams come in that order.
    // A team's average time per step runs from the race's start to its last solved step.
    public static RaceStatisticsSummary Compute(DateTime startsAt, IReadOnlyList<TeamSteps> teams)
    {
        var ranked = teams.OrderBy(team => team.Place).ToList();
        var winnerArrivedAt = ranked.FirstOrDefault()?.ArrivedAt;

        var statistics = ranked
            .Select(team => new TeamStatistics(
                team.TeamId,
                team.Place,
                team.ArrivedAt,
                team.Steps.Count,
                AverageStepTime(startsAt, team.Steps),
                team.ArrivedAt - winnerArrivedAt,
                team.MemberIds
                    .Select(memberId => new MemberSteps(memberId, team.Steps.Count(step => step.UserId == memberId)))
                    .ToList()))
            .ToList();

        return new RaceStatisticsSummary(statistics, FindFastestStep(startsAt, ranked));
    }

    private static TimeSpan? AverageStepTime(DateTime startsAt, IReadOnlyList<SolvedStep> steps)
    {
        if (steps.Count == 0)
        {
            return null;
        }

        return (steps.Max(step => step.SolvedAt) - startsAt) / steps.Count;
    }

    // For the same duration, the step of the better placed team.
    private static FastestStep? FindFastestStep(DateTime startsAt, IReadOnlyList<TeamSteps> teams)
    {
        FastestStep? fastest = null;
        foreach (var team in teams)
        {
            var previousSolvedAt = startsAt;
            foreach (var step in team.Steps.OrderBy(step => step.SolvedAt))
            {
                var duration = step.SolvedAt - previousSolvedAt;
                if (fastest is null || duration < fastest.Duration)
                {
                    fastest = new FastestStep(team.TeamId, step.UserId, step.StepNumber, duration);
                }
                previousSolvedAt = step.SolvedAt;
            }
        }

        return fastest;
    }
}
