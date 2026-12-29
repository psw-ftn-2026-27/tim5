namespace Games.Tests.Integration.Seeds;

internal static class GamesSeed
{
    public static object[] All => [.. SocialChallengeSeed.All, .. QuizSeed.All, .. LocationChallengeSeed.All, .. LocationChallengeActivationSeed.All, .. PlayerProgressSeed.All, .. TreasureHuntSeed.All, .. TreasureHuntAttemptSeed.All, .. UploadedImageSeed.All, .. HuntRaceSeed.All, .. TeamRunSeed.All, .. DeadlineReminderSeed.All];
}
