using Shared.Domain;

namespace Games.Application.LeaderboardViewing;

public sealed record LeaderboardDto(string HuntName, PageResult<LeaderboardEntryDto> Entries);
