namespace Games.Application.ProgressViewing;

// NextTitle is null when the player holds the highest title.
public sealed record PlayerProgressDto(
    int TotalXp,
    string CurrentTitle,
    NextTitleDto? NextTitle,
    List<AchievedTitleDto> TitleHistory);
