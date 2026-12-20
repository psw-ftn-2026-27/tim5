using Games.Application.PlayerProgresses;
using Games.Application.TreasureHuntAttempts;
using Games.Domain.PlayerProgresses;
using Shared.Domain;

namespace Games.Application.ProgressViewing;

public sealed class ProgressViewingQueries
{
    private readonly IPlayerProgressRepository _progressRepository;
    private readonly IPlayerProgressReadRepository _progressReadRepository;
    private readonly ITreasureHuntAttemptReadRepository _attemptReadRepository;

    public ProgressViewingQueries(
        IPlayerProgressRepository progressRepository,
        IPlayerProgressReadRepository progressReadRepository,
        ITreasureHuntAttemptReadRepository attemptReadRepository)
    {
        _progressRepository = progressRepository;
        _progressReadRepository = progressReadRepository;
        _attemptReadRepository = attemptReadRepository;
    }

    // Loads the aggregate because the titles are derived by the domain rule about thresholds.
    // A player who has not earned XP yet has no progress; a new, unsaved one gives 0 XP and Početnik.
    public async Task<PlayerProgressDto> GetProgressAsync(Guid userId)
    {
        var progress = await _progressRepository.GetByUserAsync(userId) ?? new PlayerProgress(userId);

        var nextTitle = progress.NextTitle is null
            ? null
            : new NextTitleDto(progress.NextTitle.Name, progress.NextTitle.XpThreshold - progress.TotalXp);
        var titleHistory = progress.AchievedTitles
            .Select(achieved => new AchievedTitleDto(achieved.Title.Name, achieved.AchievedAt))
            .ToList();

        return new PlayerProgressDto(progress.TotalXp, progress.CurrentTitle.Name, nextTitle, titleHistory);
    }

    public Task<PageResult<XpGainDto>> GetXpHistoryAsync(Guid userId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _progressReadRepository.GetXpHistoryAsync(userId, page, pageSize);
    }

    // A badge's name and image are not stored but derived from its place, and the name also from the hunt's name.
    // The images are the frontend's three predefined badge images.
    public async Task<List<BadgeDto>> GetBadgesAsync(Guid userId)
    {
        var badges = await _attemptReadRepository.GetBadgesAsync(userId);

        return badges
            .Select(badge => badge with
            {
                Name = $"{PlaceName(badge.Place)} – {badge.HuntName}",
                Image = $"/images/games/badges/{PlaceImage(badge.Place)}.svg"
            })
            .ToList();
    }

    private static string PlaceName(int place)
    {
        return place switch
        {
            1 => "Zlatni tragač",
            2 => "Srebrni tragač",
            _ => "Bronzani tragač"
        };
    }

    private static string PlaceImage(int place)
    {
        return place switch
        {
            1 => "gold",
            2 => "silver",
            _ => "bronze"
        };
    }
}
