using Games.Domain.Quizzes;
using Games.Domain.TreasureHunts;

namespace Games.Tests.Integration.Seeds;

internal static class TreasureHuntSeed
{
    public static readonly TreasureHunt DraftDanubeHuntWithoutChallenges = new("Blago Dunava", "Pratite tragove uz Dunav do skrivenog blaga.", 100);
    // Its location challenges are stored out of order: the gates (two hidden points) are added first,
    // then the tunnels (no hidden points) are moved before them, so the tunnels have order number 1
    // and the gates order number 2.
    public static readonly TreasureHunt DraftFortressHuntWithQuizAndTwoChallenges;

    static TreasureHuntSeed()
    {
        DraftFortressHuntWithQuizAndTwoChallenges = new("Blago tvrđave", "Rešite kviz i pronađite skrivena mesta tvrđave.", 150);
        DraftFortressHuntWithQuizAndTwoChallenges.AddQuiz("Tajne tvrđave", "Odgovorite na pitanja pre polaska u potragu.", new Location(45.2517, 19.8628),
            [
                new Question("Koliko kilometara podzemnih hodnika ima tvrđava?", [new Answer("Oko 16", true), new Answer("Oko 2", false)])
            ]);
        DraftFortressHuntWithQuizAndTwoChallenges.AddLocationChallenge("Kapije tvrđave", new Location(45.2522, 19.8615));
        DraftFortressHuntWithQuizAndTwoChallenges.AddLocationChallenge("Podzemni hodnici", new Location(45.2509, 19.8641));
        DraftFortressHuntWithQuizAndTwoChallenges.MoveLocationChallenge(DraftFortressHuntWithQuizAndTwoChallenges.LocationChallenges[1].Id, 1);
        DraftFortressHuntWithQuizAndTwoChallenges.AddHiddenPoint(DraftFortressHuntWithQuizAndTwoChallenges.LocationChallenges[0].Id,
            UploadedImageSeed.AdministratorsLinkedFortressClockPhoto.Id, new Location(45.2524, 19.8619));
        DraftFortressHuntWithQuizAndTwoChallenges.AddHiddenPoint(DraftFortressHuntWithQuizAndTwoChallenges.LocationChallenges[0].Id,
            UploadedImageSeed.AdministratorsLinkedLeopoldGatePhoto.Id, new Location(45.2519, 19.8611));
    }

    public static TreasureHunt[] All => [DraftDanubeHuntWithoutChallenges, DraftFortressHuntWithQuizAndTwoChallenges];
}
