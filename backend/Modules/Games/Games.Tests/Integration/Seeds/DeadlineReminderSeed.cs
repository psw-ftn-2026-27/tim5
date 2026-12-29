using Games.Domain.DeadlineReminders;

namespace Games.Tests.Integration.Seeds;

// Reminders set before their send time, each for the deadline its goal or attempt has in the other seeds.
internal static class DeadlineReminderSeed
{
    // Six hours before the active goal of the player with a started Karlovci attempt.
    public static readonly DeadlineReminder SixHoursBeforeAnActiveGoal;

    // One hour before the deadline of the started city center attempt, whose quiz is active.
    public static readonly DeadlineReminder OneHourBeforeAStartedCityCenterAttempt;

    // Six hours before the deadline of the galleries attempt with one entrance point discovered.
    public static readonly DeadlineReminder SixHoursBeforeAGalleriesAttemptWithOneEntrancePointDiscovered;

    // Set while the quiz of the galleries attempt in its first challenge was active, and moved when the quiz was
    // solved, so the schedule it was first set with is stale.
    public static readonly DeadlineReminder MovedWithAGalleriesAttemptInItsFirstChallenge;
    public static readonly Guid StaleScheduleOfTheMovedReminder;

    static DeadlineReminderSeed()
    {
        var goalProgress = PlayerProgressSeed.PlayerWithAnActiveAndAFulfilledGoalAndAStartedHunt;
        var goal = goalProgress.Goals[0];
        SixHoursBeforeAnActiveGoal = new DeadlineReminder(goalProgress.UserId, DeadlineKind.Goal, goal.Id, goal.ActiveDeadline);
        SixHoursBeforeAnActiveGoal.Set(6, goal.ActiveDeadline, new DateTime(2026, 11, 24, 12, 0, 0, DateTimeKind.Utc));

        var cityCenterAttempt = TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt;
        OneHourBeforeAStartedCityCenterAttempt = new DeadlineReminder(
            cityCenterAttempt.UserId, DeadlineKind.HuntAttempt, cityCenterAttempt.Id, cityCenterAttempt.ActiveDeadline);
        OneHourBeforeAStartedCityCenterAttempt.Set(
            1, cityCenterAttempt.ActiveDeadline, new DateTime(2030, 1, 9, 9, 10, 0, DateTimeKind.Utc));

        var galleriesAttempt = TreasureHuntAttemptSeed.FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered;
        SixHoursBeforeAGalleriesAttemptWithOneEntrancePointDiscovered = new DeadlineReminder(
            galleriesAttempt.UserId, DeadlineKind.HuntAttempt, galleriesAttempt.Id, galleriesAttempt.ActiveDeadline);
        SixHoursBeforeAGalleriesAttemptWithOneEntrancePointDiscovered.Set(
            6, galleriesAttempt.ActiveDeadline, new DateTime(2030, 1, 10, 10, 10, 0, DateTimeKind.Utc));

        var movedAttempt = TreasureHuntAttemptSeed.TouristOnOldTownWithAGalleriesAttemptInItsFirstChallenge;
        MovedWithAGalleriesAttemptInItsFirstChallenge = new DeadlineReminder(
            movedAttempt.UserId, DeadlineKind.HuntAttempt, movedAttempt.Id, movedAttempt.StartedAt.AddHours(24));
        MovedWithAGalleriesAttemptInItsFirstChallenge.Set(
            6, movedAttempt.StartedAt.AddHours(24), new DateTime(2030, 1, 10, 9, 10, 0, DateTimeKind.Utc));
        StaleScheduleOfTheMovedReminder = MovedWithAGalleriesAttemptInItsFirstChallenge.ScheduleId!.Value;
        MovedWithAGalleriesAttemptInItsFirstChallenge.MoveTo(
            movedAttempt.ExpiresAt, new DateTime(2030, 1, 10, 9, 30, 0, DateTimeKind.Utc));
    }

    public static DeadlineReminder[] All =>
    [
        SixHoursBeforeAnActiveGoal,
        OneHourBeforeAStartedCityCenterAttempt,
        SixHoursBeforeAGalleriesAttemptWithOneEntrancePointDiscovered,
        MovedWithAGalleriesAttemptInItsFirstChallenge
    ];
}
