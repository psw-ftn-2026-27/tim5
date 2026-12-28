namespace Games.Application.TreasureHunts;

// A hidden point's location never reaches the user, not even after they discover it.
public sealed record HuntHiddenPointPhotoDto(string PhotoUrl, bool IsDiscovered);
