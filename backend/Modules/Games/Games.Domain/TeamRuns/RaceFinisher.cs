using Games.Domain.HuntRaces;
using Games.Domain.PlayerProgresses;
using Games.Domain.TreasureHunts;

namespace Games.Domain.TeamRuns;

public static class RaceFinisher
{
    public const string XpSource = "hunt race";

    private const int BadgeCount = 3;

    // A late or repeated finish job is safe: a race that is not running or whose time is not up is left as it is.
    // The teams that reached the treasure are ranked by their arrival, the others by the number of solved steps and
    // then by the time of their last solved step. The members of the first three teams get the race badge, and only
    // the members of the teams that reached the treasure earn the hunt's XP, once per race.
    // progresses holds a progress for every member of the race's teams.
    // Returns one change for every member who earned the XP.
    public static IReadOnlyList<ProgressChange> Finish(
        HuntRace race,
        TreasureHunt hunt,
        IReadOnlyList<TeamRun> runs,
        IReadOnlyList<PlayerProgress> progresses,
        DateTime now)
    {
        if (!race.IsDueToFinish(now))
        {
            return [];
        }

        race.Finish(now);

        var ranked = runs
            .OrderBy(run => run.ArrivedAt is null)
            .ThenBy(run => run.ArrivedAt)
            .ThenByDescending(run => run.Steps.Count)
            .ThenBy(run => run.LastSolvedAt)
            .ToList();
        for (var i = 0; i < ranked.Count; i++)
        {
            var place = i + 1;
            var badge = place <= BadgeCount ? new RaceBadge(hunt.Name, place, now) : null;
            ranked[i].AwardPlace(place, badge);
        }

        var arrivedMemberIds = runs
            .Where(run => run.ArrivedAt is not null)
            .SelectMany(run => run.MemberIds);
        var changes = new List<ProgressChange>();
        foreach (var memberId in arrivedMemberIds)
        {
            var progress = progresses.Single(progress => progress.UserId == memberId);
            changes.Add(progress.EarnXp(XpSource, race.Id, hunt.Xp, now));
        }
        return changes;
    }
}
