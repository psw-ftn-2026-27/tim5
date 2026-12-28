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
    // Ready to be published: a quiz and two location challenges, each with a hidden point.
    public static readonly TreasureHunt DraftRiversideHuntReadyForPublishing;
    // Paid: Payment lists it as a product (HuntProductSeed).
    public static readonly TreasureHunt PublishedCityCenterHunt;
    // Free: Payment does not list it. Its quiz is at the Exploration seed positions at the fortress galleries.
    // Its first location challenge, the entrance, has two hidden points: one about 1 m from those positions and
    // one about 65 m from them. Its second and last, the exit, has one hidden point, also about 1 m from them.
    public static readonly TreasureHunt PublishedGalleriesHunt;
    // Free. Published here and retired in TreasureHuntAttemptSeed once its attempts are completed, because only a
    // published hunt can be started. It has three completed attempts and an interrupted one, and none is started,
    // so it can be archived.
    public static readonly TreasureHunt RetiredMuseumHunt;
    // Free. Published here, then retired and archived in TreasureHuntAttemptSeed, where TreasureHuntArchiver awards
    // the badges of its two completed attempts.
    public static readonly TreasureHunt ArchivedBridgeHunt;
    // Free. In Sremski Karlovci, about 8 km from the city center hunt, so a race search around the city center leaves it out.
    public static readonly TreasureHunt PublishedKarlovciHunt;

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

        DraftRiversideHuntReadyForPublishing = new("Blago keja", "Rešite kviz i pronađite skrivena mesta uz kej.", 120);
        DraftRiversideHuntReadyForPublishing.AddQuiz("Priče keja", "Odgovorite na pitanja pre polaska u potragu.", new Location(45.2551, 19.8552),
            [
                new Question("Koja reka teče pored keja?", [new Answer("Dunav", true), new Answer("Sava", false)])
            ]);
        DraftRiversideHuntReadyForPublishing.AddLocationChallenge("Stepenice sata", new Location(45.2548, 19.8560));
        DraftRiversideHuntReadyForPublishing.AddLocationChallenge("Rečna kapija", new Location(45.2539, 19.8571));
        DraftRiversideHuntReadyForPublishing.AddHiddenPoint(DraftRiversideHuntReadyForPublishing.LocationChallenges[0].Id,
            UploadedImageSeed.AdministratorsLinkedClockTowerStairsPhoto.Id, new Location(45.2549, 19.8562));
        DraftRiversideHuntReadyForPublishing.AddHiddenPoint(DraftRiversideHuntReadyForPublishing.LocationChallenges[1].Id,
            UploadedImageSeed.AdministratorsLinkedRiverGatePhoto.Id, new Location(45.2540, 19.8573));

        PublishedCityCenterHunt = new("Blago centra", "Rešite kviz i pronađite skrivena mesta u centru grada.", 130);
        PublishedCityCenterHunt.AddQuiz("Tajne centra", "Odgovorite na pitanja pre polaska u potragu.", new Location(45.2551, 19.8451),
            [
                new Question("Koja zgrada stoji na glavnom trgu?", [new Answer("Gradska kuća", true), new Answer("Železnička stanica", false)])
            ]);
        PublishedCityCenterHunt.AddLocationChallenge("Gradska kuća", new Location(45.2553, 19.8449));
        PublishedCityCenterHunt.AddLocationChallenge("Vrata katedrale", new Location(45.2557, 19.8452));
        PublishedCityCenterHunt.AddHiddenPoint(PublishedCityCenterHunt.LocationChallenges[0].Id,
            UploadedImageSeed.AdministratorsLinkedCityHallPhoto.Id, new Location(45.2554, 19.8447));
        PublishedCityCenterHunt.AddHiddenPoint(PublishedCityCenterHunt.LocationChallenges[1].Id,
            UploadedImageSeed.AdministratorsLinkedCathedralDoorPhoto.Id, new Location(45.2558, 19.8454));
        PublishedCityCenterHunt.Publish();

        PublishedGalleriesHunt = new("Blago galerija", "Rešite kviz i pronađite skrivena mesta u galerijama tvrđave.", 400);
        PublishedGalleriesHunt.AddQuiz("Tajne galerija", "Odgovorite na pitanja pre polaska u potragu.", new Location(45.2530, 19.8636),
            [
                new Question("Na koliko nivoa su građene galerije?", [new Answer("Na četiri", true), new Answer("Na jednom", false)])
            ]);
        PublishedGalleriesHunt.AddLocationChallenge("Ulaz u galerije", new Location(45.2530, 19.8636));
        PublishedGalleriesHunt.AddLocationChallenge("Izlaz iz galerija", new Location(45.2532, 19.8638));
        PublishedGalleriesHunt.AddHiddenPoint(PublishedGalleriesHunt.LocationChallenges[0].Id,
            UploadedImageSeed.AdministratorsLinkedGalleriesEntrancePhoto.Id, new Location(45.25301, 19.8636));
        PublishedGalleriesHunt.AddHiddenPoint(PublishedGalleriesHunt.LocationChallenges[0].Id,
            UploadedImageSeed.AdministratorsLinkedGalleriesWellPhoto.Id, new Location(45.2534, 19.8642));
        PublishedGalleriesHunt.AddHiddenPoint(PublishedGalleriesHunt.LocationChallenges[1].Id,
            UploadedImageSeed.AdministratorsLinkedGalleriesExitPhoto.Id, new Location(45.25299, 19.8636));
        PublishedGalleriesHunt.Publish();

        RetiredMuseumHunt = new("Blago muzeja", "Rešite kviz i pronađite skrivena mesta oko muzeja.", 200);
        RetiredMuseumHunt.AddQuiz("Tajne muzeja", "Odgovorite na pitanja pre polaska u potragu.", new Location(45.2560, 19.8470),
            [
                new Question("Šta se čuva u muzeju?", [new Answer("Stare slike", true), new Answer("Vozovi", false)])
            ]);
        RetiredMuseumHunt.AddLocationChallenge("Muzejska sala", new Location(45.2561, 19.8471));
        RetiredMuseumHunt.AddLocationChallenge("Muzejska bašta", new Location(45.2563, 19.8474));
        RetiredMuseumHunt.AddHiddenPoint(RetiredMuseumHunt.LocationChallenges[0].Id,
            UploadedImageSeed.AdministratorsLinkedMuseumHallPhoto.Id, new Location(45.2562, 19.8472));
        RetiredMuseumHunt.AddHiddenPoint(RetiredMuseumHunt.LocationChallenges[1].Id,
            UploadedImageSeed.AdministratorsLinkedMuseumGardenPhoto.Id, new Location(45.2564, 19.8475));
        RetiredMuseumHunt.Publish();

        ArchivedBridgeHunt = new("Blago mosta", "Rešite kviz i pronađite skrivena mesta oko mosta.", 180);
        ArchivedBridgeHunt.AddQuiz("Tajne mosta", "Odgovorite na pitanja pre polaska u potragu.", new Location(45.2475, 19.8650),
            [
                new Question("Preko koje reke vodi most?", [new Answer("Preko Dunava", true), new Answer("Preko Tise", false)])
            ]);
        ArchivedBridgeHunt.AddLocationChallenge("Stub mosta", new Location(45.2476, 19.8651));
        ArchivedBridgeHunt.AddLocationChallenge("Kula mosta", new Location(45.2478, 19.8654));
        ArchivedBridgeHunt.AddHiddenPoint(ArchivedBridgeHunt.LocationChallenges[0].Id,
            UploadedImageSeed.AdministratorsLinkedBridgePillarPhoto.Id, new Location(45.2477, 19.8652));
        ArchivedBridgeHunt.AddHiddenPoint(ArchivedBridgeHunt.LocationChallenges[1].Id,
            UploadedImageSeed.AdministratorsLinkedBridgeTowerPhoto.Id, new Location(45.2479, 19.8655));
        ArchivedBridgeHunt.Publish();

        PublishedKarlovciHunt = new("Blago Karlovaca", "Rešite kviz i pronađite skrivena mesta u Sremskim Karlovcima.", 160);
        PublishedKarlovciHunt.AddQuiz("Tajne Karlovaca", "Odgovorite na pitanja pre polaska u potragu.", new Location(45.2025, 19.9344),
            [
                new Question("Koja česma stoji na glavnom trgu?", [new Answer("Četiri lava", true), new Answer("Tri vuka", false)])
            ]);
        PublishedKarlovciHunt.AddLocationChallenge("Česma četiri lava", new Location(45.2026, 19.9345));
        PublishedKarlovciHunt.AddLocationChallenge("Kapela mira", new Location(45.2040, 19.9390));
        PublishedKarlovciHunt.AddHiddenPoint(PublishedKarlovciHunt.LocationChallenges[0].Id,
            UploadedImageSeed.AdministratorsLinkedKarlovciFountainPhoto.Id, new Location(45.2027, 19.9346));
        PublishedKarlovciHunt.AddHiddenPoint(PublishedKarlovciHunt.LocationChallenges[1].Id,
            UploadedImageSeed.AdministratorsLinkedKarlovciChapelPhoto.Id, new Location(45.2041, 19.9391));
        PublishedKarlovciHunt.Publish();
    }

    public static TreasureHunt[] All => [DraftDanubeHuntWithoutChallenges, DraftFortressHuntWithQuizAndTwoChallenges, DraftRiversideHuntReadyForPublishing, PublishedCityCenterHunt, PublishedGalleriesHunt, RetiredMuseumHunt, ArchivedBridgeHunt, PublishedKarlovciHunt];
}
