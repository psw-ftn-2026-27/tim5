using Games.Domain.HuntRaces;
using Games.Domain.SocialChallenges;
using Games.Domain.TreasureHunts;

namespace Games.Domain.TeamRuns;

public static class RaceStarter
{
    // A late or repeated start job is safe: a race whose start has not come, or that is no longer scheduled,
    // is left as it is and gets no runs. A race on a hunt that is no longer published is cancelled.
    public static IReadOnlyList<TeamRun> Start(HuntRace race, TreasureHunt hunt, DateTime now)
    {
        if (!race.IsDueToStart(now))
        {
            return [];
        }
        if (hunt.Status != ChallengeStatus.Published)
        {
            race.Cancel();
            return [];
        }

        race.Start(now);
        if (race.Status != RaceStatus.Running)
        {
            return [];
        }

        return race.Teams
            .Where(team => !team.IsExcluded)
            .Select(team => new TeamRun(race.Id, team.Id, hunt.Id, team.Members.Select(member => member.UserId)))
            .ToList();
    }
}
