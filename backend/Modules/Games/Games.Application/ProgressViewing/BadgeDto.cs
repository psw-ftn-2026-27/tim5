namespace Games.Application.ProgressViewing;

// Name and Image are not stored: the read repository leaves them empty and ProgressViewingQueries derives them
// from the place and the hunt's name.
public sealed record BadgeDto(
    string? Name,
    string? Image,
    int Place,
    Guid HuntId,
    string HuntName,
    DateTime AwardedAt);
