namespace Games.Application.RaceRegistration;

// The range of the start includes both ends. The distance is measured from the player's saved position to the hunt's
// quiz, so the client does not send a position.
public sealed record RaceSearchDto(
    DateTime StartsFrom,
    DateTime StartsTo,
    double MaxDistanceInMeters,
    RaceSortOrder SortBy);
